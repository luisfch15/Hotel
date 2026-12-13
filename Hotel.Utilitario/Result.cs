using System;
using System.Collections.Generic;
using System.Text;

namespace Hotel.Utilitario
{
    /// <summary>
    /// Envoltorio estándar de respuesta entre capas para devolver datos o un mensaje de error controlado.
    /// </summary>
    public class Result<T>
    {
        public bool Success { get; set; }
        public T? Data { get; set; }
        public string Error { get; set; }

        public Result()
        {
            Success = true;
            Error = "";
        }

        protected Result(bool success, T data, string error)
        {
            Success = success;
            Data = data;
            Error = error;
        }

        public static Result<T> Ok(T data) => new (true, data, null!);

        public static Result<T> Fail(string error) => new (false, default!, error);
    }
}
