# 🚀 Patent Validator API

API backend en .NET 8 para validar si una invención es innovadora o si ya existe una patente similar, utilizando PatentsView API y Google Gemini AI.

## 🎯 Características

- ✅ Búsqueda de patentes similares en la base de datos de PatentsView
- ✅ Análisis de similitud usando Google Gemini AI
- ✅ Traducción automática español/inglés
- ✅ Score de innovación (0-100)
- ✅ Recomendaciones personalizadas
- ✅ API RESTful con Swagger
- ✅ Logging con Serilog
- ✅ CORS configurado para React

## 📋 Requisitos Previos

- .NET 8 SDK
- Visual Studio 2022 / VS Code / Rider
- API Keys:
  - PatentsView API Key (obtener en https://patentsview.org/)
  - Google Gemini API Key (obtener en https://makersuite.google.com/app/apikey)
  - DeepL API Key (opcional, para mejor traducción)

## 🔧 Instalación

### 1. Clonar el repositorio
```bash
git clone <tu-repositorio>
cd PatentValidator.API
```

### 2. Configurar las API Keys

Edita el archivo `appsettings.json` y agrega tus API keys:

```json
{
  "ApiSettings": {
    "PatentsViewApiKey": "TU_PATENTS_VIEW_API_KEY",
    "GeminiApiKey": "TU_GOOGLE_GEMINI_API_KEY",
    "DeepLApiKey": "TU_DEEPL_API_KEY_OPCIONAL"
  }
}
```

**⚠️ IMPORTANTE:** Nunca subas tus API keys a Git. Considera usar User Secrets:

```bash
dotnet user-secrets init
dotnet user-secrets set "ApiSettings:PatentsViewApiKey" "tu-key"
dotnet user-secrets set "ApiSettings:GeminiApiKey" "tu-key"
```

### 3. Restaurar paquetes
```bash
dotnet restore
```

### 4. Ejecutar la aplicación
```bash
dotnet run
```

La API estará disponible en:
- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`
- Swagger: `https://localhost:5001/swagger`

## 📡 Endpoints de la API

### POST /api/patents/validate

Valida si una invención es innovadora o si ya existe una patente similar.

**Request Body:**
```json
{
  "title": "Dispositivo de energía solar portátil",
  "description": "Un dispositivo compacto que convierte energía solar en electricidad utilizando paneles fotovoltaicos de alta eficiencia y almacenamiento en baterías de iones de litio",
  "category": "renewable energy",
  "keywords": ["solar", "portable", "battery"],
  "language": "es"
}
```

**Response (200 OK):**
```json
{
  "isInnovative": true,
  "innovationScore": 75,
  "status": "innovative",
  "message": "Tu idea es innovadora con algunos elementos conocidos. Buen potencial de patentabilidad.",
  "aiAnalysis": "Análisis detallado de la IA...",
  "recommendations": [
    "Considera realizar una búsqueda más exhaustiva",
    "Documenta todos los aspectos técnicos",
    "Consulta con un abogado de patentes"
  ],
  "similarPatents": [
    {
      "patentNumber": "US1234567",
      "title": "Portable Solar Energy Device",
      "abstract": "A device for converting solar energy...",
      "patentDate": "2020-01-15T00:00:00",
      "similarityScore": 85,
      "url": "https://patents.google.com/patent/US1234567",
      "inventors": ["John Doe", "Jane Smith"],
      "assignee": "Solar Tech Inc."
    }
  ]
}
```

### GET /api/patents/health

Health check del servicio.

**Response:**
```json
{
  "status": "healthy",
  "timestamp": "2026-02-15T10:30:00Z",
  "service": "Patent Validator API"
}
```

### GET /api/patents/config-status

Verifica el estado de la configuración.

## 🏗️ Arquitectura del Proyecto

```
PatentValidator.API/
├── Controllers/
│   └── PatentsController.cs          # API endpoints
├── Services/
│   ├── IServices.cs                  # Interfaces
│   ├── PatentService.cs              # Lógica principal
│   ├── PatentsViewService.cs         # Integración PatentsView
│   ├── GeminiService.cs              # Integración Gemini AI
│   └── TranslationService.cs         # Servicio de traducción
├── Models/
│   ├── PatentValidationRequest.cs    # DTO Request
│   ├── PatentValidationResponse.cs   # DTO Response
│   └── PatentsViewModels.cs          # Modelos PatentsView
├── Configuration/
│   └── ApiSettings.cs                # Configuración
├── Program.cs                        # Punto de entrada
├── appsettings.json                  # Configuración
└── PatentValidator.API.csproj        # Proyecto
```

## 🔄 Flujo de Funcionamiento

1. **Usuario envía solicitud** → POST /api/patents/validate
2. **Traducción** → Si es español, traduce a inglés
3. **Búsqueda en PatentsView** → Busca patentes similares
4. **Análisis con IA** → Gemini analiza similitud
5. **Generación de respuesta** → Construye respuesta con score
6. **Traducción de resultados** → Traduce al idioma original
7. **Respuesta al usuario** → Envía resultado completo

## 🧪 Testing con Postman/cURL

### Ejemplo con cURL:

```bash
curl -X POST https://localhost:5001/api/patents/validate \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Sistema de riego inteligente",
    "description": "Un sistema automatizado que utiliza sensores IoT para optimizar el riego de cultivos",
    "category": "agriculture",
    "language": "es"
  }'
```

## 🌐 Integración con React Frontend

### Ejemplo de llamada desde React:

```javascript
const validatePatent = async (patentData) => {
  try {
    const response = await fetch('http://localhost:5000/api/patents/validate', {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify(patentData),
    });

    const result = await response.json();
    console.log(result);
  } catch (error) {
    console.error('Error:', error);
  }
};
```

## 🔐 Seguridad

- ✅ HTTPS habilitado
- ✅ CORS configurado
- ✅ Validación de modelos
- ✅ Logging de errores
- ✅ User Secrets para API keys
- ⚠️ Recuerda NO subir API keys al repositorio

## 📊 Logging

Los logs se guardan en:
- Consola (desarrollo)
- Archivo: `logs/patent-validator-YYYYMMDD.log`

## 🚀 Despliegue

### Docker (Opcional)

Crear Dockerfile:
```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app
COPY . .
RUN dotnet restore
RUN dotnet publish -c Release -o out

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/out .
ENTRYPOINT ["dotnet", "PatentValidator.API.dll"]
```

Construir y ejecutar:
```bash
docker build -t patent-validator-api .
docker run -p 5000:80 patent-validator-api
```

### Azure / AWS

1. Publicar con:
```bash
dotnet publish -c Release
```

2. Subir a tu servicio cloud preferido
3. Configurar variables de entorno para API keys

## 🆘 Troubleshooting

### Error: "API key is missing"
- Verifica que configuraste correctamente las API keys en `appsettings.json` o User Secrets

### Error: "CORS policy"
- Asegúrate de que la URL del frontend está en la lista de CORS permitidos en `Program.cs`

### Error: "PatentsView API timeout"
- Verifica tu conexión a internet
- Comprueba que tu API key de PatentsView es válida

## 📝 Notas de Desarrollo

- La API de PatentsView tiene límites de rate (verifica tu plan)
- Gemini API tiene 60 requests/minuto gratis
- Los logs ayudan a debuggear problemas de integración

## 🤝 Contribuciones

Las contribuciones son bienvenidas. Por favor:
1. Fork el proyecto
2. Crea una rama para tu feature
3. Commit tus cambios
4. Push a la rama
5. Abre un Pull Request

## 📄 Licencia

MIT License - Ver archivo LICENSE para más detalles

## 👨‍💻 Autor

Tu nombre - [GitHub](https://github.com/tu-usuario)

## 🔗 Enlaces Útiles

- [PatentsView API Docs](https://patentsview.org/apis/api-endpoints)
- [Google Gemini API Docs](https://ai.google.dev/docs)
- [.NET 8 Documentation](https://learn.microsoft.com/dotnet/)
- [DeepL API Docs](https://www.deepl.com/docs-api)
