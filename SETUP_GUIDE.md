# 📖 Guía de Configuración Paso a Paso

## ✅ Paso 1: Instalar Requisitos

### 1.1 Instalar .NET 8 SDK

**Windows:**
1. Descarga desde: https://dotnet.microsoft.com/download/dotnet/8.0
2. Ejecuta el instalador
3. Verifica: `dotnet --version` en CMD/PowerShell

**macOS:**
```bash
brew install dotnet@8
```

**Linux (Ubuntu):**
```bash
wget https://dot.net/v1/dotnet-install.sh
chmod +x dotnet-install.sh
./dotnet-install.sh --channel 8.0
```

### 1.2 Instalar Editor (Elige uno)

- **Visual Studio 2022 Community** (Windows/Mac) - Recomendado
- **Visual Studio Code** + C# Extension
- **JetBrains Rider**

---

## ✅ Paso 2: Obtener API Keys GRATIS

### 2.1 Google Gemini API Key (OBLIGATORIO)

1. Ve a: https://makersuite.google.com/app/apikey
2. Inicia sesión con tu cuenta de Google
3. Click en "Create API Key"
4. Copia la key generada (empieza con "AIza...")

**Límites gratuitos:**
- 60 requests por minuto
- 1 millón de tokens al mes
- ✅ Suficiente para desarrollo

### 2.2 PatentsView API Key (OBLIGATORIO)

1. Ve a: https://patentsview.org/apis/api-endpoints
2. Registrate para obtener API key
3. Copia tu API key

### 2.3 DeepL API Key (OPCIONAL)

1. Ve a: https://www.deepl.com/pro-api
2. Regístrate para el plan gratuito
3. Límite: 500,000 caracteres/mes
4. Copia tu API key

**Nota:** Si no usas DeepL, Gemini hará las traducciones automáticamente.

---

## ✅ Paso 3: Configurar el Proyecto

### 3.1 Abrir el Proyecto

**Con Visual Studio:**
1. Abre `PatentValidator.API.csproj`
2. Visual Studio cargará todo automáticamente

**Con VS Code:**
1. Abre la carpeta `PatentValidator.API`
2. VS Code detectará el proyecto .NET

**Con terminal:**
```bash
cd PatentValidator.API
dotnet restore
```

### 3.2 Configurar API Keys

**Opción A: User Secrets (Recomendado para desarrollo)**

```bash
cd PatentValidator.API

# Inicializar User Secrets
dotnet user-secrets init

# Configurar keys
dotnet user-secrets set "ApiSettings:PatentsViewApiKey" "TU_PATENTS_VIEW_KEY"
dotnet user-secrets set "ApiSettings:GeminiApiKey" "TU_GEMINI_KEY"
dotnet user-secrets set "ApiSettings:DeepLApiKey" "TU_DEEPL_KEY"
```

**Opción B: appsettings.Development.json**

Edita el archivo `appsettings.Development.json`:

```json
{
  "ApiSettings": {
    "PatentsViewApiKey": "PEGA_TU_KEY_AQUI",
    "GeminiApiKey": "PEGA_TU_KEY_AQUI",
    "DeepLApiKey": "PEGA_TU_KEY_AQUI_O_DEJA_VACIO"
  }
}
```

⚠️ **IMPORTANTE:** Si usas esta opción, NO subas este archivo a Git.

---

## ✅ Paso 4: Ejecutar el Proyecto

### 4.1 Desde Visual Studio

1. Presiona `F5` o click en el botón "▶ Run"
2. El navegador abrirá automáticamente Swagger

### 4.2 Desde VS Code

1. Presiona `F5` o usa la terminal:
```bash
dotnet run
```

### 4.3 Desde Terminal

```bash
cd PatentValidator.API
dotnet run
```

**Verás algo como:**
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5001
```

---

## ✅ Paso 5: Probar la API

### 5.1 Abrir Swagger

Abre en tu navegador:
```
https://localhost:5001/swagger
```

Verás la documentación interactiva de la API.

### 5.2 Probar el Health Check

**En Swagger:**
1. Expande `GET /api/patents/health`
2. Click en "Try it out"
3. Click en "Execute"

**Con cURL:**
```bash
curl http://localhost:5000/api/patents/health
```

**Respuesta esperada:**
```json
{
  "status": "healthy",
  "timestamp": "2026-02-15T10:30:00Z",
  "service": "Patent Validator API"
}
```

### 5.3 Probar Validación de Patente

**En Swagger:**
1. Expande `POST /api/patents/validate`
2. Click en "Try it out"
3. Pega este JSON en el body:

```json
{
  "title": "Sistema de riego inteligente con IA",
  "description": "Un sistema automatizado que utiliza sensores IoT y aprendizaje automático para optimizar el riego de cultivos en tiempo real",
  "category": "agriculture",
  "language": "es"
}
```

4. Click en "Execute"
5. Espera 5-10 segundos (está consultando APIs externas)

**Con cURL:**
```bash
curl -X POST http://localhost:5000/api/patents/validate \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Sistema de riego inteligente con IA",
    "description": "Un sistema automatizado que utiliza sensores IoT",
    "language": "es"
  }'
```

---

## ✅ Paso 6: Revisar los Logs

Los logs se guardan en:
```
PatentValidator.API/logs/patent-validator-YYYYMMDD.log
```

También se muestran en la consola donde ejecutaste `dotnet run`.

---

## 🔧 Troubleshooting Común

### Error: "Could not find a part of the path"
**Solución:** Asegúrate de estar en el directorio correcto:
```bash
cd PatentValidator.API
dotnet run
```

### Error: "API key is missing or invalid"
**Solución:** 
1. Verifica que configuraste las API keys correctamente
2. Para User Secrets: `dotnet user-secrets list`
3. Para archivo: revisa `appsettings.Development.json`

### Error: "Unable to bind to https://localhost:5001"
**Solución:** El puerto ya está en uso. Cambia el puerto en `Program.cs` o:
```bash
dotnet run --urls "http://localhost:5555"
```

### Error: "CORS policy has blocked"
**Solución:** Asegúrate de que tu frontend React está en las URLs permitidas en `Program.cs`:
```csharp
.WithOrigins("http://localhost:3000", "http://localhost:5173")
```

### Error: Timeout al consultar PatentsView
**Solución:**
1. Verifica tu conexión a internet
2. Intenta con una query más simple
3. Revisa que tu API key de PatentsView sea válida

---

## ✅ Paso 7: Integrar con React (Siguiente paso)

Una vez que la API funciona correctamente:

1. **Clona o crea tu proyecto React**
2. **Instala Axios:**
```bash
npm install axios
```

3. **Crea un servicio API:**
```javascript
// services/patentApi.js
import axios from 'axios';

const API_URL = 'http://localhost:5000/api/patents';

export const validatePatent = async (patentData) => {
  const response = await axios.post(`${API_URL}/validate`, patentData);
  return response.data;
};
```

4. **Usa en tu componente:**
```javascript
import { validatePatent } from './services/patentApi';

const handleSubmit = async (formData) => {
  try {
    const result = await validatePatent(formData);
    console.log(result);
  } catch (error) {
    console.error('Error:', error);
  }
};
```

---

## 📚 Próximos Pasos Sugeridos

1. ✅ Familiarízate con Swagger
2. ✅ Prueba diferentes queries
3. ✅ Revisa los logs para entender el flujo
4. ✅ Lee el código de los servicios
5. ✅ Crea tu frontend React
6. ✅ Personaliza los mensajes y respuestas
7. ✅ Agrega features adicionales

---

## 🆘 ¿Necesitas Ayuda?

Si encuentras problemas:

1. **Revisa los logs:** Busca errores en la consola y en el archivo de log
2. **Verifica las API keys:** Asegúrate de que están configuradas correctamente
3. **Prueba con Postman:** Usa herramientas como Postman para probar los endpoints
4. **Revisa el README:** Más información detallada en `README.md`

---

## 🎉 ¡Listo!

Si llegaste hasta aquí y todo funciona, ¡felicidades! 

Tienes:
- ✅ Backend .NET funcionando
- ✅ Integración con PatentsView
- ✅ IA de Gemini analizando patentes
- ✅ API lista para conectar con React

**Ahora puedes:**
- Construir tu frontend React
- Personalizar la lógica de negocio
- Agregar más features
- Desplegar en la nube

¡Buena suerte con tu proyecto! 🚀
