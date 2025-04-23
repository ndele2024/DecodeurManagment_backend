using CabloBackEnd.DTO;
using CabloBackEnd.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CabloBackEnd.Services
{
    public class OperationService : IOperationService
    {
        private HttpClient httpClient = new HttpClient();
        public async Task<HttpResponseMessage> ExecuteOperation(OperationDTO operation)
        {
            var response = await httpClient.PostAsJsonAsync(
               "https://wflageol-uqtr.net/decoder",
               operation
            );

            return response;
        }

        public async Task<string> GetInfoAsync(string address)
        {
            OperationDTO operation = new OperationDTO();
            operation.Address = address;
            operation.Action = "info";
            bool again = false;
            string result = "";

            do
            {
                try
                {
                    //var response = await httpClient.PostAsync(url, content);
                    var response = await httpClient.PostAsJsonAsync(
                        "https://wflageol-uqtr.net/decoder",
                        operation
                    );
                    Console.WriteLine($"[{DateTime.Now}] Status: {response.StatusCode}");
                    if (response.IsSuccessStatusCode)
                    {
                        var stringData = response.Content.ReadAsStringAsync().Result;
                        Console.WriteLine(stringData);
                        again = (stringData.Contains("inactive"));
                        result = stringData;
                    }
                    else
                    {
                        again = true;
                        result = response.ReasonPhrase;
                        Console.WriteLine($"{(int)response.StatusCode} {response.ReasonPhrase}");
                    }
                }
                catch (Exception ex)
                {
                    again = false ;
                    result = ex.Message;
                    Console.WriteLine($"Erreur : {ex.Message}");
                }

                await Task.Delay(3000); // Attendre 3 secondes
            }
            while (again);

            return result;
        }
    }
}
