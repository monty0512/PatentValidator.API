# Ejemplos de Requests para Testing

## Request Básico (Español)

```json
POST http://localhost:5000/api/patents/validate
Content-Type: application/json

{
  "title": "Dispositivo de carga inalámbrica universal",
  "description": "Un dispositivo que puede cargar múltiples dispositivos electrónicos de diferentes marcas simultáneamente usando tecnología de carga inalámbrica por inducción magnética. Incluye detección automática de dispositivos y ajuste de potencia.",
  "category": "electronics",
  "keywords": ["wireless", "charging", "universal"],
  "language": "es"
}
```

## Request Básico (Inglés)

```json
POST http://localhost:5000/api/patents/validate
Content-Type: application/json

{
  "title": "AI-powered plant growth optimizer",
  "description": "An artificial intelligence system that analyzes plant health using computer vision and adjusts environmental conditions (light, temperature, humidity) automatically to optimize growth rates.",
  "category": "agriculture",
  "keywords": ["AI", "plant", "automation"],
  "language": "en"
}
```

## Request con Categoría Específica

```json
POST http://localhost:5000/api/patents/validate
Content-Type: application/json

{
  "title": "Sistema de purificación de agua por nanofiltración",
  "description": "Un sistema compacto de purificación de agua que utiliza membranas de nanofiltración con nanotubos de carbono para eliminar contaminantes y microorganismos. El sistema incluye sensores IoT para monitoreo de calidad en tiempo real.",
  "category": "water treatment",
  "keywords": ["water", "purification", "nanofilter", "IoT"],
  "language": "es"
}
```

## Request Minimalista

```json
POST http://localhost:5000/api/patents/validate
Content-Type: application/json

{
  "title": "Batería de grafeno de carga rápida",
  "description": "Batería recargable que utiliza grafeno como material del electrodo permitiendo cargas completas en menos de 5 minutos",
  "language": "es"
}
```

## Health Check

```
GET http://localhost:5000/api/patents/health
```

## Config Status

```
GET http://localhost:5000/api/patents/config-status
```

---

## Testing con cURL

### Validar Patente (Linux/Mac)

```bash
curl -X POST http://localhost:5000/api/patents/validate \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Robot autónomo de limpieza solar",
    "description": "Robot que se mueve autónomamente sobre paneles solares para limpiarlos, utilizando IA para detectar suciedad y optimizar rutas de limpieza",
    "category": "robotics",
    "language": "es"
  }'
```

### Health Check

```bash
curl http://localhost:5000/api/patents/health
```

---

## Testing con PowerShell (Windows)

```powershell
$body = @{
    title = "Dron agrícola con IA"
    description = "Dron equipado con cámaras multiespectrales y IA para monitorear cultivos, detectar plagas y enfermedades de forma temprana"
    category = "agriculture"
    language = "es"
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5000/api/patents/validate" `
                  -Method Post `
                  -Body $body `
                  -ContentType "application/json"
```

---

## Casos de Prueba Sugeridos

### 1. Invención Muy Innovadora
```json
{
  "title": "Sistema de teletransportación cuántica de información",
  "description": "Dispositivo que utiliza entrelazamiento cuántico para transmitir información instantáneamente a cualquier distancia",
  "language": "es"
}
```
**Resultado esperado:** Score alto (85-100), status "innovative"

### 2. Invención Posiblemente Existente
```json
{
  "title": "Smartphone con pantalla táctil",
  "description": "Un teléfono móvil con pantalla táctil capacitiva que permite interactuar con aplicaciones",
  "language": "es"
}
```
**Resultado esperado:** Score bajo (0-30), status "existing"

### 3. Invención con Elementos Similares
```json
{
  "title": "Sistema solar doméstico con IA",
  "description": "Paneles solares para hogares que utilizan inteligencia artificial para predecir consumo y optimizar almacenamiento de energía",
  "language": "es"
}
```
**Resultado esperado:** Score medio (50-70), status "similar"

---

## Respuestas Esperadas

### Respuesta Exitosa (Innovadora)
```json
{
  "isInnovative": true,
  "innovationScore": 85,
  "status": "innovative",
  "message": "Tu idea es innovadora con algunos elementos conocidos. Buen potencial de patentabilidad.",
  "aiAnalysis": "Tu invención presenta características únicas...",
  "recommendations": [
    "Documenta todos los aspectos técnicos de tu invención",
    "Consulta con un abogado de patentes",
    "Considera realizar una búsqueda internacional"
  ],
  "similarPatents": []
}
```

### Respuesta con Patentes Similares
```json
{
  "isInnovative": false,
  "innovationScore": 35,
  "status": "similar",
  "message": "Se encontraron patentes relacionadas...",
  "aiAnalysis": "Existen varias patentes similares...",
  "recommendations": [
    "Revisa las patentes similares encontradas",
    "Identifica qué hace única tu invención",
    "Considera modificar aspectos específicos"
  ],
  "similarPatents": [
    {
      "patentNumber": "US1234567",
      "title": "Similar invention title",
      "abstract": "Description...",
      "patentDate": "2020-05-15",
      "similarityScore": 85,
      "url": "https://patents.google.com/patent/US1234567",
      "inventors": ["John Doe"],
      "assignee": "Tech Corp"
    }
  ]
}
```

### Error (Validación)
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Title": ["El título es requerido"]
  }
}
```

---

## Notas

- Los tiempos de respuesta varían entre 3-10 segundos dependiendo de las APIs externas
- La primera llamada puede ser más lenta debido a la inicialización
- Gemini tiene límite de 60 requests/minuto en el tier gratuito
- PatentsView puede tener límites dependiendo de tu API key
