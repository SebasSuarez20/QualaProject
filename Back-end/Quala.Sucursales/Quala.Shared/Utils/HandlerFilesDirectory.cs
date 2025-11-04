using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Quala.Shared.Utils
{
    /*================================================================================
DESCRIPCIÓN GENERAL:
HandlerFilesDirectory es una clase utilitaria para la gestión de archivos en el 
servidor, implementando el patrón Builder para permitir la configuración fluida 
de operaciones antes de la creación o eliminación de archivos.

Características principales:
- Permite especificar la carpeta destino, nombre de archivo, extensión y el archivo 
  a procesar mediante métodos encadenables.
- Soporta eliminación segura de archivos existentes.
- Crea directorios automáticamente si no existen y guarda archivos de manera 
  asincrónica.
- El patrón Builder facilita la construcción de la operación paso a paso de manera 
  legible y reusable, evitando la sobrecarga de constructores y parámetros largos.

Propósito:
Centralizar la lógica de manipulación de archivos, proporcionando una interfaz 
fluida y segura para subir, configurar y eliminar archivos en la aplicación.
================================================================================*/

    public class HandlerFilesDirectory
    {

        private string folderPath = string.Empty;
        private string path = string.Empty;
        private IFormFile? file = null;
        private string extension = "";


        public HandlerFilesDirectory DeleteAfterFile(string? url) {

            try
            {
                if(url is not null)
                {
                    if (File.Exists(url)) File.Delete(url);
                }

            }catch(FileNotFoundException ex)
            {
                throw new FileNotFoundException(ex.Message);
            }
            return this;
        }
        public HandlerFilesDirectory GetFolderPath(string folder)
        {
            this.folderPath = folder;
            return this;
        }

        public HandlerFilesDirectory GetPath(string path)
        {
            this.path = path;
            return this;
        }

        public HandlerFilesDirectory GetIFormFile(IFormFile file)
        {
            this.file = file;
            return this;
        }

        public HandlerFilesDirectory GetExtension(string extension = ".png")
        {
            this.extension = extension;
            return this;
        }

        public async Task<string> CreateDirectoryAndFileAsync()
        {

            try
            {

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                var result = $"{this.path}{this.extension}";

                var fileName = $"{Guid.NewGuid().ToString()}{this.extension}";
                var filePath = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                return fileName;
            }
            catch (FileNotFoundException ex) {

                Console.WriteLine("Error ", ex.Message);
                throw new FileNotFoundException("Error ", ex);               
                
            }

        }

    }
}
