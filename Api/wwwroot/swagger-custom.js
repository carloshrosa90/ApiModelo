// Script para interceptar requisições OAuth e mapear parâmetros
(function() {
    'use strict';
    
    // Flag para evitar execução dupla
    if (window.oauthInterceptorInitialized) {
        return;
    }
    window.oauthInterceptorInitialized = true;
    
    // Variável para armazenar o token JWT
    let currentAccessToken = null;
    
    // Função para remover elementos desnecessários
    function removeSpecificElements() {
        // Remove apenas o texto "Client credentials location:" (com dois pontos)
        const allElements = document.querySelectorAll('*');
        allElements.forEach(element => {
            if (element.textContent && element.textContent.trim() === 'Client credentials location:') {
                element.style.display = 'none';
            }
        });

        // Remove apenas o texto "client_id:" (com dois pontos)
        allElements.forEach(element => {
            if (element.textContent && element.textContent.trim() === 'client_id:') {
                element.style.display = 'none';
            }
        });

        // Remove o select que contém "Authorization header" e "Request body"
        const selects = document.querySelectorAll('select');
        selects.forEach(select => {
            const options = select.querySelectorAll('option');
            let hasAuthHeader = false;
            let hasRequestBody = false;
            
            options.forEach(option => {
                const optionText = option.textContent.toLowerCase();
                if (optionText.includes('authorization header')) hasAuthHeader = true;
                if (optionText.includes('request body')) hasRequestBody = true;
            });
            
            if (hasAuthHeader && hasRequestBody) {
                select.style.display = 'none';
            }
        });

        // Remove campos input com name="client_id"
        const clientIdInputs = document.querySelectorAll('input[name="client_id"]');
        clientIdInputs.forEach(input => {
            input.style.display = 'none';
        });

        // Remove campos select com name="client_credentials_location"
        const clientCredSelects = document.querySelectorAll('select[name="client_credentials_location"]');
        clientCredSelects.forEach(select => {
            select.style.display = 'none';
        });

        // Remove a seção de scopes
        const scopesSection = document.querySelector('.scopes');
        if (scopesSection) {
            scopesSection.style.display = 'none';
        }

        // Remove elementos que contenham "Scopes:"
        allElements.forEach(element => {
            if (element.textContent && element.textContent.includes('Scopes:')) {
                element.style.display = 'none';
            }
        });

        // Remove checkboxes de scopes
        const scopeCheckboxes = document.querySelectorAll('input[data-value="api"]');
        scopeCheckboxes.forEach(checkbox => {
            const wrapper = checkbox.closest('.checkbox');
            if (wrapper) {
                wrapper.style.display = 'none';
            }
        });
    }

    // Função para verificar se é uma requisição OAuth do Swagger
    function isSwaggerOAuthRequest(url, method, data) {
        console.log('🔍 Verificando se é requisição OAuth:', { url, method, data });
        
        // Verifica se é uma requisição POST para o endpoint de token
        const isTokenEndpoint = url && 
            (url.includes('/api/AutenticacaoForm/token') || 
             url.includes('AutenticacaoForm/token') ||
             url.includes('/token')) && 
            method && method.toLowerCase() === 'post';
        
        console.log('📍 É endpoint de token?', isTokenEndpoint);
        
        if (!isTokenEndpoint) return false;
        
        // Verifica se contém parâmetros OAuth padrão (originais ou mapeados)
        if (data && typeof data === 'string') {
            const hasOAuthParams = data.includes('grant_type=') || 
                                 data.includes('username=') || 
                                 data.includes('password=') || 
                                 data.includes('Usuario=') || 
                                 data.includes('Senha=') || 
                                 data.includes('refresh_token=') ||
                                 data.includes('TokenAtualizacao=');
            
            console.log('📋 Contém parâmetros OAuth?', hasOAuthParams);
            return hasOAuthParams;
        }
        
        console.log('❌ Não contém dados ou não é string');
        return false;
    }

    // Função para interceptar e mapear requisições OAuth
    function interceptOAuthRequests() {
        // Intercepta XMLHttpRequest
        const originalXHROpen = XMLHttpRequest.prototype.open;
        const originalXHRSend = XMLHttpRequest.prototype.send;

        XMLHttpRequest.prototype.open = function(method, url, async, user, password) {
            this._method = method;
            this._url = url;
            return originalXHROpen.call(this, method, url, async, user, password);
        };

        XMLHttpRequest.prototype.send = function(data) {
            // Verifica se é uma requisição OAuth do Swagger
            if (isSwaggerOAuthRequest(this._url, this._method, data)) {
                console.log('🔍 Interceptando requisição OAuth XMLHttpRequest:', this._url);
                console.log('📝 Dados originais:', data);
                
                // Mapeia os parâmetros OAuth padrão para o formato esperado pelo controller
                let mappedData = data;
                
                // Para o endpoint de token (login)
                if (this._url.includes('/token') && !this._url.includes('/atualizar-token')) {
                    // Mapeia username -> Usuario e password -> Senha (PascalCase)
                    mappedData = mappedData.replace(/username=/g, 'Usuario=');
                    mappedData = mappedData.replace(/password=/g, 'Senha=');
                    console.log('🔄 Mapeamento para login (XMLHttpRequest):', mappedData);
                }
                
                // Para o endpoint de refresh token
                if (this._url.includes('/atualizar-token')) {
                    // Mapeia refresh_token -> TokenAtualizacao (PascalCase)
                    mappedData = mappedData.replace(/refresh_token=/g, 'TokenAtualizacao=');
                    console.log('🔄 Mapeamento para refresh token (XMLHttpRequest):', mappedData);
                }
                
                data = mappedData;
                console.log('✅ Dados finais enviados (XMLHttpRequest):', data);
            }
            
            return originalXHRSend.call(this, data);
        };

        // Intercepta fetch
        const originalFetch = window.fetch;
        window.fetch = function(url, options) {
            // Verifica se é uma requisição OAuth do Swagger
            const isOAuthRequest = isSwaggerOAuthRequest(url, options?.method, options?.body);
            
            if (isOAuthRequest) {
                console.log('🔍 Interceptando requisição OAuth Fetch:', url);
                console.log('📝 Dados originais:', options.body);
                console.log('📝 Tipo de dados:', typeof options.body);
                console.log('📝 É FormData?', options.body instanceof FormData);
                
                // Mapeia os parâmetros OAuth padrão para o formato esperado pelo controller
                let mappedBody = options.body;
                
                // Para o endpoint de token (login)
                if (url.includes('/token') && !url.includes('/atualizar-token')) {
                    if (typeof mappedBody === 'string') {
                        // Mapeia username -> Usuario e password -> Senha (PascalCase)
                        mappedBody = mappedBody.replace(/username=/g, 'Usuario=');
                        mappedBody = mappedBody.replace(/password=/g, 'Senha=');
                        console.log('🔄 Mapeamento string para login:', mappedBody);
                    } else if (mappedBody instanceof FormData) {
                        // Se for FormData, remove os campos antigos e adiciona os novos
                        const usuario = mappedBody.get('username');
                        const senha = mappedBody.get('password');
                        if (usuario && senha) {
                            mappedBody.delete('username');
                            mappedBody.delete('password');
                            mappedBody.append('Usuario', usuario);
                            mappedBody.append('Senha', senha);
                            console.log('🔄 Mapeamento FormData para login:', 'Usuario=' + usuario + ', Senha=' + senha);
                        }
                    }
                }
                
                // Para o endpoint de refresh token
                if (url.includes('/atualizar-token')) {
                    if (typeof mappedBody === 'string') {
                        // Mapeia refresh_token -> TokenAtualizacao (PascalCase)
                        mappedBody = mappedBody.replace(/refresh_token=/g, 'TokenAtualizacao=');
                        console.log('🔄 Mapeamento string para refresh token:', mappedBody);
                    } else if (mappedBody instanceof FormData) {
                        const refreshToken = mappedBody.get('refresh_token');
                        if (refreshToken) {
                            mappedBody.delete('refresh_token');
                            mappedBody.append('TokenAtualizacao', refreshToken);
                            console.log('🔄 Mapeamento FormData para refresh token:', 'TokenAtualizacao=' + refreshToken);
                        }
                    }
                }
                
                options.body = mappedBody;
                console.log('✅ Dados finais enviados (fetch):', options.body);
                
                // Intercepta a resposta para extrair o token
                return originalFetch.call(this, url, options).then(response => {
                    console.log('📡 Resposta recebida:', response.status, response.statusText);
                    
                    if (response.ok && url.includes('/token')) {
                        response.clone().json().then(data => {
                            // Verifica tanto os nomes antigos quanto os novos
                            const accessToken = data.access_token || data.tokenAcesso;
                            if (accessToken) {
                                currentAccessToken = accessToken;
                                
                                // Força o Swagger UI a usar o token
                                if (window.ui && window.ui.preauthorizeApi) {
                                    window.ui.preauthorizeApi('oauth2', currentAccessToken);
                                }
                            }
                        }).catch(err => {
                            // Erro silencioso ao processar resposta OAuth
                        });
                    }
                    return response;
                });
            } else {
                // Adiciona o token JWT manualmente se disponível
                if (currentAccessToken && options && options.headers) {
                    options.headers['Authorization'] = `Bearer ${currentAccessToken}`;
                }
            }
            
            return originalFetch.call(this, url, options);
        };
    }

    // Executa apenas uma vez
    removeSpecificElements();
    interceptOAuthRequests();

    // Observer para detectar mudanças no DOM
    const observer = new MutationObserver(function(mutations) {
        mutations.forEach(function(mutation) {
            if (mutation.type === 'childList' && mutation.addedNodes.length > 0) {
                removeSpecificElements();
                
                mutation.addedNodes.forEach(function(node) {
                    if (node.nodeType === 1) {
                        if (node.classList && (node.classList.contains('auth-wrapper') || node.classList.contains('auth-container'))) {
                            setTimeout(function() {
                                removeSpecificElements();
                            }, 50);
                        }
                    }
                });
            }
        });
    });

    // Inicia o observer quando o DOM estiver pronto
    if (document.body) {
        observer.observe(document.body, {
            childList: true,
            subtree: true
        });
    } else {
        document.addEventListener('DOMContentLoaded', function() {
            observer.observe(document.body, {
                childList: true,
                subtree: true
            });
        });
    }

    // Executa periodicamente para garantir
    setInterval(function() {
        removeSpecificElements();
    }, 1000);
})(); 