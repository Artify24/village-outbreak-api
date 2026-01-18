using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VillageOutbreakAPI.Models;

namespace VillageOutbreakAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubmitController : ControllerBase
    {
        private readonly HttpClient _httpClient;

        public SubmitController(IHttpClientFactory factory)
        {
           _httpClient = factory.CreateClient();
        }

        // POST NEW VILLAGE CASES
        [HttpPost]
        public async Task<ActionResult> SubmitVillageCases([FromBody] DailyReportDto dto)
        {
            try
            {
                var add_report = await _httpClient.PostAsJsonAsync("http://localhost:5024/api/DailyReport", dto);

                if (!add_report.IsSuccessStatusCode)
                {
                    var error = await add_report.Content.ReadAsStringAsync();
                    return StatusCode((int)add_report.StatusCode, error);
                }

                var get_Villages = await _httpClient.GetAsync($"http://localhost:5024/api/Village/{dto.VillageId}");
                if (!get_Villages.IsSuccessStatusCode)
                {
                    var error = await get_Villages.Content.ReadAsStringAsync();
                    return StatusCode((int)get_Villages.StatusCode, error);
                }

                var villageData = await get_Villages.Content.ReadFromJsonAsync<VillageDto>();

                var data = new
                {
                    population = villageData!.Population,
                    diarrhea_cases = villageData.VillageCases!.DiarrheaCases,
                    typhoid_cases = villageData.VillageCases!.TyphoidCases,
                    cholera_cases = villageData.VillageCases!.CholeraCases,
                    lag_7d_diarrhea = villageData.VillageCases!.Lag7dDiarrhea,
                    lag_14d_diarrhea = villageData.VillageCases!.Lag14dDiarrhea,
                    lag_30d_diarrhea = villageData.VillageCases!.Lag30dDiarrhea,
                    lag_7d_typhoid = villageData.VillageCases!.Lag7dTyphoid,
                    lag_14d_typhoid = villageData.VillageCases!.Lag14dTyphoid,
                    lag_30d_typhoid = villageData.VillageCases!.Lag30dTyphoid,
                    lag_7d_cholera = villageData.VillageCases!.Lag7dCholera,
                    lag_14d_cholera = villageData.VillageCases!.Lag14dCholera,
                    lag_30d_cholera = villageData.VillageCases!.Lag30dCholera,
                    env_risk = villageData.EnvRisk,
                    is_monsoon = villageData.IsMonsoon==true ? 1:0,
                    sanitation_index = villageData.Saturation,

                };

                var requestBody = new
                {
                        data = data
                };

                var OutbreakPrediction = await _httpClient.PostAsJsonAsync("http://localhost:8000/predict", requestBody);

                if (!OutbreakPrediction.IsSuccessStatusCode)
                {
                    var error = await OutbreakPrediction.Content.ReadAsStringAsync();
                    return StatusCode((int)OutbreakPrediction.StatusCode, error);
                }
                var predictionResult = await OutbreakPrediction.Content.ReadFromJsonAsync<PredictionDto>();

                double probability = predictionResult!.Prediction;

                string outbreakFlag = "LOW";
                if (probability < 0.55)
                {
                    outbreakFlag = "LOW";
                }
                else if (probability  < 0.7)
                {
                    outbreakFlag = "MEDIUM";
                }
                else
                {
                    outbreakFlag = "HIGH";
                }


                // Sending data to outbreak log API

                var outbreaklog = new 
                {
                    Probability = probability,
                    RiskLevel = outbreakFlag
                };

                var store_outbreakdata = await _httpClient.PostAsJsonAsync($"http://localhost:5024/api/OutbreakPrediction/{dto.VillageId}",outbreaklog);
                if (!store_outbreakdata.IsSuccessStatusCode)
                {
                    var error = await store_outbreakdata.Content.ReadAsStringAsync();
                    return StatusCode((int)store_outbreakdata.StatusCode, error);
                }

                return Ok(new
                {
                    probability,
                    RiskLevel = outbreakFlag
                });
  
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
           
    }
}