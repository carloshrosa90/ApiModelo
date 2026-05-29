// <summary>
// Configuração e inicialização da API Modelo
// </summary>

// Importações necessárias para autenticação, documentação e configuração da API
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using Swashbuckle.AspNetCore.SwaggerUI;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Reflection;
using Microsoft.Data.SqlClient;
using Modelo.Aplicacao.Utilitario.Helpers;
using Modelo.Dominio.Interfaces;
using Modelo.Infraestrutura.Dados;
using Modelo.Aplicacao.Interfaces;
using Modelo.Aplicacao.Servico;
using Modelo.Aplicacao.Utilitarios.Modelo;
using System.Text.Json;

// Criação do builder da aplicação
var builder = WebApplication.CreateBuilder(args);

// <summary>
// Configuração do ambiente e carregamento dos arquivos de configuração
// Carrega appsettings.json e appsettings.{ambiente}.json
// </summary>
var environment = builder.Environment;
builder.Configuration
    .SetBasePath(environment.ContentRootPath)
    .AddJsonFile("configuracao.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"configuracao.{environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

// <summary>
// Configuração do CORS (Cross-Origin Resource Sharing)
// Define políticas diferentes baseadas no ambiente (Dev, QA, Prod)
// </summary>
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", policy =>
    {
        if (environment.IsDevelopment())
        {
            policy.WithOrigins("http://10.1.150.8/G5_Cadastro/")
                  .AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        }
        else if (environment.IsProduction())
        {
            policy.WithOrigins("https://perfil.global5.com.br/G5_Cadastro/")
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        }
        else // QA
        {
            policy.WithOrigins("http://10.1.150.32/G5_Cadastro/")
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        }
    });
});

// <summary>
// Configuração dos controllers e serialização JSON
// Mantém o case original das propriedades
// </summary>
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = null;
});
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

// <summary>
// Configuração do Swagger/OpenAPI para documentação da API
// </summary>
builder.Services.AddSwaggerGen(c =>
{
    // Configuração padrão para o ambiente atual
    var version = "v1";
    var title = $"Projeto modelo WebApi - {environment.EnvironmentName}";
    var description = environment.IsDevelopment() ? "Ambiente de Desenvolvimento" :
                     environment.IsProduction() ? "Ambiente de Produção" : "Ambiente de Testes";

    c.SwaggerDoc(version, new OpenApiInfo
    {
        Title = title,
        Version = version,
        Description = description,
        Contact = new OpenApiContact
        {
            Name = "Suporte G5",
            Email = ""
        }
    });

    // Configuração de segurança OAuth 2.0
    c.AddSecurityDefinition("oauth2", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.OAuth2,
        Flows = new OpenApiOAuthFlows
        {
            Password = new OpenApiOAuthFlow
            {
                TokenUrl = new Uri("/api/AutenticacaoForm/token", UriKind.Relative),
                RefreshUrl = new Uri("/api/AutenticacaoForm/token/atualizar-token", UriKind.Relative)
            }
        },
        Description = "Autenticação OAuth 2.0 com usuário e senha"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "oauth2"
                }
            },
            Array.Empty<string>()
        }
    });

    // Configurando para mostrar apenas o nome da classe sem namespace
    c.CustomSchemaIds(type => 
    {
        if (type.IsGenericType)
        {
            var genericTypeName = type.GetGenericTypeDefinition().Name;
            var typeArguments = type.GetGenericArguments();
            var typeArgumentNames = string.Join("_", typeArguments.Select(t => 
            {
                // Para tipos genéricos aninhados, pegar o nome completo
                if (t.IsGenericType)
                {
                    var innerGenericName = t.GetGenericTypeDefinition().Name;
                    var innerTypeArgs = t.GetGenericArguments();
                    var innerTypeNames = string.Join("_", innerTypeArgs.Select(inner => inner.Name));
                    return $"{innerGenericName.TrimEnd('`')}_{innerTypeNames}";
                }
                return t.Name;
            }));
            return $"{genericTypeName.TrimEnd('`')}_{typeArgumentNames}";
        }
        return type.Name;
    });
    
    // Incluir comentários XML se existirem
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
    
    // Garantir que todos os controllers sejam descobertos
    c.SwaggerGeneratorOptions.DescribeAllParametersInCamelCase = false;
    
    // Cadastrar filtros para garantir que todos os controllers sejam incluídos
    c.DocInclusionPredicate((docName, apiDesc) => true);
    
    // Configuração para tipos genéricos
    c.UseAllOfToExtendReferenceSchemas();
    c.UseOneOfForPolymorphism();
    c.SelectDiscriminatorNameUsing(type => type.Name);
});

// <summary>
// Configuração da autenticação JWT
// Define os parâmetros de validação do token
// </summary>

var key = Encoding.ASCII.GetBytes(builder.Configuration["JWT:Secret"] ?? throw new ArgumentNullException("JWT:Secret não configurado"));
builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(x =>
{
    x.RequireHttpsMetadata = false;
    x.SaveToken = true;
    x.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero // Remove o delay padrão na validação do tempo de expiração
    };

    // Configuração de eventos para customizar respostas de erro
    x.Events = new JwtBearerEvents
    {
        OnChallenge = context =>
        {
            // Impede o processamento padrão primeiro
            context.HandleResponse();
            
            // Quando não há token ou token é inválido
            var resposta = new ApiResposta<object>
            {
                Successo = false,
                Messagem = "Acesso não autorizado",
                Erro = new List<string> { "Token de inválido ou expirado. Realize a autenticação." },
                Dado = null,
                DataHora = DateTime.UtcNow
            };

            context.Response.StatusCode = 401;
            context.Response.ContentType = "application/json";

            var jsonResponse = JsonSerializer.Serialize(resposta, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            context.Response.WriteAsync(jsonResponse);

            return Task.CompletedTask;
        }
    };




});



// Singleton: Uma única instância para toda a aplicação
// Transient: Nova instância a cada solicitação

// <summary>
// Registro dos serviços da aplicação
// Singleton: Uma única instância para toda a aplicação
// Transient: Nova instância a cada solicitação
// Scoped: Uma instância por requisição HTTP
// </summary>

// Registro dos helpers (Scoped)
builder.Services.AddScoped<IIpHelper, IpHelper>();

// Registro da conexão SQL (Scoped)
builder.Services.AddScoped<SqlConnection>(provider =>
{
    var configuration = provider.GetRequiredService<IConfiguration>();
    return new SqlConnection(configuration.GetConnectionString("DefaultConnection"));
});

// Registro do Unit of Work (Scoped) - gerencia todos os repositórios
builder.Services.AddScoped<IUnidadeDeTrabalho>(provider =>
{
    var connection = provider.GetRequiredService<SqlConnection>();
    var ipHelper = provider.GetRequiredService<IIpHelper>();
    return new UnidadeDeTrabalho(connection, ipHelper);
});

// Registro dos serviços genéricos (Scoped) - novo padrão DDD com Unit of Work genérico
builder.Services.AddScoped<IAutenticacaoServico, AutenticacaoServico>();
//builder.Services.AddScoped<ITokenServico, TokenServico>();
builder.Services.AddScoped<IGrupoMercadoriaServico, GrupoMercadoriaServico>();
builder.Services.AddScoped<IGrupoMercadoriaRepository>(provider =>
{
    var unitOfWork = provider.GetRequiredService<IUnidadeDeTrabalho>();
    return new GrupoMercadoriaRepositorio(unitOfWork);
});

// Registro dos repositórios específicos (Scoped)
builder.Services.AddScoped<ITokenRepositorio>(provider =>
{
    var unitOfWork = provider.GetRequiredService<IUnidadeDeTrabalho>();
    return new TokenRepositorio(unitOfWork);
});
builder.Services.AddScoped<IUsuarioRepositorio>(provider =>
{
    var unitOfWork = provider.GetRequiredService<IUnidadeDeTrabalho>();
    var ipHelper = provider.GetRequiredService<IIpHelper>();
    return new UsuarioRepositorio(unitOfWork, ipHelper);
});

// <summary>
// Configuração do HttpContext para acesso em toda a aplicação
// </summary>
builder.Services.AddHttpContextAccessor();

// Construção da aplicação
var app = builder.Build();

// <summary>
// Configuração do Swagger UI e middlewares da aplicação
// </summary>
app.UseSwagger();

// Configuração para servir arquivos estáticos (CSS e JS customizados)
app.UseStaticFiles();

app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", $"{environment.EnvironmentName} - v1");

    // Configurações adicionais do SwaggerUI
    c.DocExpansion(DocExpansion.List);
    c.DefaultModelsExpandDepth(-1); // Oculta o esquema na parte inferior
    c.DisplayRequestDuration();

    // Configurações OAuth 2.0 para o AutenticacaoFormController
    c.OAuthClientId(""); // String vazia para não mostrar client_id
    c.OAuthAppName("Swagger UI");
    c.OAuthUsePkce();
    c.OAuthScopes(new string[] { }); // Array vazio para não mostrar scopes
    c.OAuthRealm(""); // Remove realm

    // Carrega script e CSS customizados
    c.InjectJavascript("/swagger-custom.js");
    c.InjectStylesheet("/swagger-custom.css");

    // Configurações adicionais de segurança para produção
    if (environment.IsProduction())
    {
        c.EnableDeepLinking();
        c.EnableFilter();
        c.EnableValidator();
    }
});

// <summary>
// Configuração do tratamento de erros baseado no ambiente
// </summary>
if (!environment.IsProduction())
{
    // Em desenvolvimento, mostra página de erro detalhada
    app.UseDeveloperExceptionPage();
}
else
{
    // Em produção, usa página de erro genérica e HSTS
    app.UseExceptionHandler("/Erro");
    app.UseHsts();
}

// <summary>
// Configuração dos middlewares na ordem correta
// </summary>
app.UseHttpsRedirection(); // Redireciona HTTP para HTTPS
app.UseCors("CorsPolicy"); // Aplica a política CORS

app.UseAuthentication(); // Habilita autenticação
app.UseAuthorization(); // Habilita autorização

// Mapeia os controllers
app.MapControllers();

// Inicia a aplicação
app.Run();
