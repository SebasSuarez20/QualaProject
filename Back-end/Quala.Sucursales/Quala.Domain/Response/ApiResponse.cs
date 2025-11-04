using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Quala.Domain.Response
{
    /*================================================================================
DESCRIPCIÓN GENERAL:
ApiResponse<T> es una clase genérica diseñada para estandarizar la respuesta 
de los endpoints de la API. Permite encapsular:

- El código de estado HTTP (StatusCode).
- Un mensaje de éxito o información (Message).
- Los datos retornados de la operación (Data).
- Un mensaje de error opcional (Error), que se ignora si es nulo al serializar a JSON.

Propósito:
Proporcionar un formato uniforme y consistente para todas las respuestas de la 
API, facilitando el manejo de errores, la depuración y la integración con 
clientes front-end o servicios externos.
================================================================================*/

    public class ApiResponse<T>
    {
        public HttpStatusCode StatusCode { get; set; }
        public string? Message { get; set; }
        public T? Data { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Error { get; set; }
    }
}
