using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace DebugSimulator
{
    internal static class Program
    {
        static void Main(string[] args)
        {
            var payload = new
            {
                provider = new
                {
                    name = "Counter-Strike: Global Offensive",
                    appid = 730,
                    version = 13795,
                    steamid = "123456789"
                },

                map = new
                {
                    name = "de_mirage",
                    phase = "live",
                    round = 12
                },

                round = new
                {
                    phase = "freezetime"
                },

                player = new
                {
                    team = "T",
                    activity = "playing",

                    state = new
                    {
                        health = 100,
                        armor = 100,
                        money = 5400
                    },

                    weapons = new
                    {
                        weapon_0 = new
                        {
                            name = "weapon_ak47",
                            type = "Rifle",
                            state = "active"
                        },

                        weapon_1 = new
                        {
                            name = "weapon_smokegrenade",
                            type = "Grenade",
                            state = "holstered"
                        }
                    }
                }
            };

            var json = JsonSerializer.Serialize(payload);

            Task.Run(async () =>
            {
                using (HttpClient client = new())
                {
                    while (true)
                    {
                       _ = await client.PostAsync("http://127.0.0.1:31337/", new StringContent(json, Encoding.UTF8, "application/json"));

                        Console.WriteLine("Sent fake GSI");

                        await Task.Delay(1000);
                    }
                }
            });

            while (true)
            {
                Thread.Sleep(1500);
            }

            Console.WriteLine("Hello World!");
        }
    }
}