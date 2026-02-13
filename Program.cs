using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace AESClientApp
{
    public class Program
    {
        private const string clientId = "TestClient02";
        private const string Base64Key = "g2vTQ4THJZyhQF0Ed3Jt7NsBQbk+xhLthVBGhzt3eQM=";
        private const string Base64IV = "MhSVGLqOE4sVkL0GD7ACwA==";

        private const string ApiBAseUrl = "https://localhost:7100/";
        static async Task Main(string[] args)
        {
            Console.WriteLine("AES Client Application");
            Console.WriteLine("--------------------:");

            using (var httpClient = new HttpClient { BaseAddress = new Uri(ApiBAseUrl) })
            {
                httpClient.DefaultRequestHeaders.Add("ClientId", clientId);

                var encryptionService = new AesEncryptionService(Base64Key, Base64IV);

                try
                {
                    Console.WriteLine("Fetching All EMployee:");
                    var employees = await GetAllEmployeesAsync(httpClient, encryptionService);
                    DisplayEmployess(employees);

                    Console.WriteLine("\nCreating a new Employee:");

                    var newEmployee = new Employee
                    {
                        Name = "Rupesh",
                        Salary = 50000m
                    };

                    var createdEmployee = await CreateEmployeeAsync(httpClient, encryptionService, newEmployee);
                    Console.WriteLine($"Created Employee: ID={createdEmployee.id}, Name={createdEmployee.Name}, Salary={createdEmployee.Salary}");

                    Console.WriteLine("\nFetching All EMployee by ID....");
                    var fetchedEmployee = await GetEmployeeByIdAsync(httpClient, encryptionService, createdEmployee.id);
                    Console.WriteLine($"Fetched Employee: ID={fetchedEmployee.id}, Name={fetchedEmployee.Name}, Salary={fetchedEmployee.Salary}");

                    // update existing employee
                    Console.WriteLine("Updating the exsitng emplyee");
                    fetchedEmployee.Name = "Rupesh Singh";
                    fetchedEmployee.Salary =  12000m;
                    bool updatedSucess = await UpdatedEmployeeAsync(httpClient, encryptionService, fetchedEmployee,fetchedEmployee.id);
                    Console.WriteLine(updatedSucess ? "Employee updated successfully" : "Failed ");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"An error occurred: {ex.Message}");

                }

                Console.WriteLine("\n All Operations completed");
            }
        }

        private static  async Task<List<Employee>> GetAllEmployeesAsync(HttpClient httpClient, AesEncryptionService encryptionService)
        {
            var response = await httpClient.GetAsync("api/employee");
            response.EnsureSuccessStatusCode();

            string encrptedResponse = await response.Content.ReadAsStringAsync();
            string decrpytedResponse = encryptionService.DecryptString(encrptedResponse);

            var employees = JsonSerializer.Deserialize<List<Employee>>(decrpytedResponse, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if(employees ==  null)
            {
                throw new Exception("Deseriliation return null for GetAllEmployesAsync");
            }

            return employees;
        }

        private static async Task<Employee> CreateEmployeeAsync(HttpClient httpClient, AesEncryptionService aesEncryptionService,Employee employee)
        {
            string plainJson = JsonSerializer.Serialize(employee);
            string encryptedString = aesEncryptionService.EncryptString(plainJson);

            var content = new StringContent(encryptedString, Encoding.UTF8, "application/json");
            var response = await httpClient.PostAsync("api/employee", content);

            response.EnsureSuccessStatusCode();
            string encryptedResponse = await response.Content.ReadAsStringAsync();
            string decrpytedResponse = aesEncryptionService.DecryptString(encryptedResponse);

            var createdEmployee = JsonSerializer.Deserialize<Employee>(decrpytedResponse, new JsonSerializerOptions { PropertyNameCaseInsensitive = true});

            if (createdEmployee == null) {
                throw new Exception("Deserialization returned null for created employee async");
            }

            return createdEmployee;

        }


        private static async Task<Employee> GetEmployeeByIdAsync(HttpClient httpClient, AesEncryptionService aesEncryptionService, int id)
        {
            var response = await httpClient.GetAsync($"api/employee/{id}");
            response.EnsureSuccessStatusCode();
            string encryptedResponse = await response.Content.ReadAsStringAsync();
            string decrpytedResponse = aesEncryptionService.DecryptString(encryptedResponse);

            var createdEmployee = JsonSerializer.Deserialize<Employee>(decrpytedResponse, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (createdEmployee == null)
            {
                throw new Exception("Deserialization returned null for created employee async");
            }

            return createdEmployee;
        }

        private static async Task<bool> UpdatedEmployeeAsync(HttpClient httpClient, AesEncryptionService aesEncryptionService, Employee employee,int id)
        {
            string plainJson = JsonSerializer.Serialize(employee);
            string encryptedJson = aesEncryptionService.EncryptString(plainJson);

            var content = new StringContent(encryptedJson, Encoding.UTF8, "application/json");
            var response = await httpClient.PutAsync($"api/employee/{id}", content);             

            return response.IsSuccessStatusCode;
        } 

        private static async Task<bool> DeleteEmployeeAsync(HttpClient httpClient, AesEncryptionService aesEncryptionService, int id)
        {
            var response = await httpClient.DeleteAsync($"api/employee/{id}");
            return response.IsSuccessStatusCode;
        }

        private static void DisplayEmployess(List<Employee> employees)
        {
            if(employees == null || employees.Count == 0)
            {
                Console.WriteLine("Employees: ");
                return;
            }

            Console.WriteLine("Employee: ");
            foreach (Employee employee in employees)
            {
                Console.WriteLine(employee.Name);
            }
        }

    }
}