using Insurance.Policy.Api.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;

namespace Insurance.Policy.Api.Controllers
{
    [ApiController]
    // changes the behavior of controller
    // simply tells that treat this as an api

    [Route("api/policy")]
    // this is URL mapping

    public class PolicyController : ControllerBase // controller base tells that only api based controller no mvc stuff
    {
        [HttpPost]
        

        public IActionResult SampleName([FromBody] CreatePolicyRequest req )
        {
            return Ok();
        }
       
        

    }
}
