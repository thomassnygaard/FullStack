using FeedbackSystem.Modules.Analytics.Core.DTO;
using FeedbackSystem.Modules.Analytics.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace FeedbackSystem.Modules.Analytics.Api.Controllers
{
    internal class AnalyticsController : BaseController
    {
        private readonly IAnalyticsService _analyticsService;

        public AnalyticsController(IAnalyticsService analyticsService)
        {
            _analyticsService = analyticsService;
        }

        [HttpGet("traffic")]
        public async Task<ActionResult<int>>  GetFeedbackTraffic(string from, string to)
        {
            var fromDate = DateTimeOffset.Parse(from);
            var toDate = DateTimeOffset.Parse(to);
            var result = await _analyticsService.GetFeedbackTraffic(fromDate, toDate);
            Console.WriteLine(result);
            return Ok(result);
        }
        

        [HttpGet("average-processing-time")]
        public async Task<ActionResult<double>> GetAverageFeedbackProcessingTime(string from, string to)
        {
            var fromDate = DateTimeOffset.Parse(from);
            var toDate = DateTimeOffset.Parse(to);
            var result = await _analyticsService.GetAverageFeedbackProcessingTime(fromDate, toDate);
            Console.WriteLine(result);
            return Ok(result);
        }
        
        
        [HttpGet("total-feedbacks-by-types")]
        public async Task<ActionResult<TotalFeedbacksByTypeDto>> GetTotalFeedbacksByTypes(string from, string to)
        {
            var fromDate = DateTimeOffset.Parse(from);
            var toDate = DateTimeOffset.Parse(to);
            var result = await _analyticsService.GetTotalFeedbacksByTypes(fromDate, toDate);
            return Ok(result);
        }
    }
}