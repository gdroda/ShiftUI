using System.Net.Http.Json;

namespace ShiftUI
{
    internal class ShiftUI
    {
        private static readonly HttpClient _httpclient = new();
        private static readonly string baseURL = "https://localhost:7263";

        static async Task Main(string[] args)
        {
            try
            {
                await MainMenu();
            }
            finally
            {
                _httpclient.Dispose();
            }
            
        }

        private async static Task<List<Shift>> GetShifts(HttpClient client)
        {
            try
            {
                var shiftsList = await client.GetFromJsonAsync<List<Shift>>($"{baseURL}/api/Shifts");
                return shiftsList ?? new();
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Connection error: {ex}");
                return new();
            }
            catch
            {
                return new();
            }
        }

        private async static Task PrintShifts(List<Shift> shiftList)
        {
            Console.Clear();
            foreach(Shift shift in shiftList)
            {
                Console.WriteLine($"{shift.Id}\t{shift.ShiftStart}\t{shift.ShiftEnd}\t{shift.ShiftDuration}");
            }
            Console.WriteLine("\nPress ENTER to return");
            Console.ReadLine();
        }

        private async static Task MainMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("1. Get Shifts");
                Console.WriteLine("2. Exit");
                string? input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        var shiftList = await GetShifts(_httpclient);
                        await PrintShifts(shiftList);
                        break;
                    case "2":
                        return;
                    default:
                        continue;
                }
            }
            
        }
    }
}