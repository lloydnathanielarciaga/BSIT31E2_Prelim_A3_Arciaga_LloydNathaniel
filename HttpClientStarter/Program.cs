
using System.Net.Http.Json;

using var client = new HttpClient();

var requestBody = new StringContent("{\r\n  \"id\": 100,\r\n  \"name\": \"Jane Doe\",\r\n  \"username\": \"janedoe\",\r\n  \"email\": \"jane@example.com\",\r\n  \"isActive\": true,\r\n  \"roles\": [\"admin\", \"editor\"],\r\n  \"address\": {\r\n    \"street\": \"123 Main St\",\r\n    \"city\": \"Metropolis\",\r\n    \"zipcode\": \"12345\"\r\n  }\r\n}");

var response = await client.PostAsync("https://jsonplaceholder.typicode.com/posts", requestBody);

var body = await response.Content.ReadAsStringAsync();

Console.WriteLine("===== OPTIONS =====");
Console.WriteLine("A - GET");
Console.WriteLine("B - POST");
Console.WriteLine("C - PUT");
Console.WriteLine("D - DELETE");
Console.Write("Choose an option: ");
string user_input = Console.ReadLine();

if (user_input == "A")
{
    response = await client.GetAsync("https://jsonplaceholder.typicode.com/posts");
}
else if (user_input == "B")
{
    response = await client.PostAsync("https://jsonplaceholder.typicode.com/posts", requestBody);
    Console.WriteLine(body);
}
else if (user_input == "C")
{
    response = await client.PutAsync("https://jsonplaceholder.typicode.com/posts/1", requestBody);
    Console.WriteLine(body);
}
else if (user_input == "D")
{
    response = await client.DeleteAsync("https://jsonplaceholder.typicode.com/posts/1");
}
else 
{
    Console.WriteLine("");
    return;
}

// ✅ Show response details
//Console.WriteLine($"Status Code: {(int)response.StatusCode}");
//Console.WriteLine($"Status: {response.StatusCode}");
//Console.WriteLine($"Is Success: {response.IsSuccessStatusCode}");
//Console.WriteLine($"Raw response: {response}");