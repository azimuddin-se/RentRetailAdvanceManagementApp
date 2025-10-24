using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RentRetailManagement.BLL.Entity;
using RentRetailManagement.DAL.IRentRetailManagementRepo;
using System.Text.Json;

namespace RentRetailManagement.API.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class RentRetailManagmentContoller : ControllerBase
    {
        private ISM_Repo _sm_Repo;
        public RentRetailManagmentContoller(ISM_Repo sm_Repo)
        {
            _sm_Repo = sm_Repo;
        }
        [HttpPost]
        public IActionResult SaveShowroomProfileData([FromBody] ApiRequest<Object> request)
        {
            if (request == null || request.Data == null)
                return BadRequest("Invalid data received");

            try
            {
                SM_ShowroomProfile showroomProfile = JsonConvert.DeserializeObject<SM_ShowroomProfile>(request.Data.ToString());

                var result = _sm_Repo.SaveShowroomProfileData(showroomProfile);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = "Error saving data", details = ex.Message });
            }
        }
        [HttpPost]
        public IActionResult SavePaymentInfoList([FromBody] ApiRequest<Object> request)
        {
            if (request == null || request.Data == null)
                return BadRequest("Invalid data received");

            try
            {
                List<SM_PaymentInfo> paymentInfoList = JsonConvert.DeserializeObject<List<SM_PaymentInfo>>(request.Data.ToString());

                var result = _sm_Repo.SavePaymentInfoList(paymentInfoList, request.RequestedBy);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = "Error saving data", details = ex.Message });
            }
        }
        [HttpPost]
        public IActionResult SaveUserInfoList([FromBody] ApiRequest<Object> request)
        {
            if (request?.Data == null)
                return BadRequest("Invalid data received");

            try
            {
                List<SM_UserInfo> userInfoList = JsonConvert.DeserializeObject<List<SM_UserInfo>>(request.Data.ToString());

                var result = _sm_Repo.SaveUserInfoList(userInfoList, request.RequestedBy);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = "Error saving user info", details = ex.Message });
            }
        }

        [HttpPost]
        public IActionResult SaveUploadFileList([FromBody] ApiRequest<Object> request)
        {
            if (request?.Data == null)
                return BadRequest("Invalid data received");

            try
            {
                List<SM_UploadedFile> uploadedFileList = JsonConvert.DeserializeObject<List<SM_UploadedFile>>(request.Data.ToString());

                var result = _sm_Repo.SaveUploadFileList(uploadedFileList, request.RequestedBy);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = "Error saving uploaded files", details = ex.Message });
            }
        }
        #region Fetch Methods

        [HttpPost]
        public async Task<IActionResult> GetShowroomProfileById([FromBody] ApiRequest<string> request)
        {
            if (string.IsNullOrEmpty(request?.Data))
                return BadRequest("Invalid showroom ID");

            try
            {
                var result = await _sm_Repo.GetShowroomProfileById(request.Data);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = "Error fetching showroom profile", details = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CheckShowroomId([FromBody] ApiRequest<string> request)
        {
            if (string.IsNullOrEmpty(request?.Data))
                return BadRequest("Invalid showroom ID");

            try
            {
                var result = await _sm_Repo.CheckShowroomId(request.Data.ToString());
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = "Error fetching showroom id", details = ex.Message });
            }
        }
        [HttpGet]
        public IActionResult GetDistrictList()
        {
            try
            {
                var result = _sm_Repo.GetDistrictList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = "Error saving data", details = ex.Message });
            }
        }
        [HttpPost]
        public async Task<IActionResult> GetThanaList([FromBody] ApiRequest<string> request)
        {
            if (string.IsNullOrEmpty(request?.Data))
                return BadRequest("Invalid District ID");

            try
            {
                var result = _sm_Repo.GetThanaList(Convert.ToInt32(request.Data));
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = "Error fetching showroom id", details = ex.Message });
            }
        }
        //[HttpPost]
        //public async Task<IActionResult> GetPaymentInfoList([FromBody] ApiRequest<string> request)
        //{
        //    if (string.IsNullOrEmpty(request?.Data))
        //        return BadRequest("Invalid showroom ID");

        //    try
        //    {
        //        var result = await _sm_Repo.GetPaymentInfoList(request.Data);
        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(400, new { message = "Error fetching payment info list", details = ex.Message });
        //    }
        //}

        //[HttpPost]
        //public async Task<IActionResult> GetUserInfoList([FromBody] ApiRequest<string> request)
        //{
        //    if (string.IsNullOrEmpty(request?.Data))
        //        return BadRequest("Invalid showroom ID");

        //    try
        //    {
        //        var result = await _sm_Repo.GetUserInfoList(request.Data);
        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(400, new { message = "Error fetching user info list", details = ex.Message });
        //    }
        //}

        //[HttpPost]
        //public async Task<IActionResult> GetUploadedFileList([FromBody] ApiRequest<string> request)
        //{
        //    if (string.IsNullOrEmpty(request?.Data))
        //        return BadRequest("Invalid showroom ID");

        //    try
        //    {
        //        var result = await _sm_Repo.GetUploadedFileList(request.Data);
        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(400, new { message = "Error fetching uploaded files", details = ex.Message });
        //    }
        //}

        #endregion
        [HttpGet]
        public IActionResult GetMenus()
        {
            try
            {
                //SM_ShowroomProfile showroomProfile = JsonConvert.DeserializeObject<SM_ShowroomProfile>(request.Data.ToString());

                var result = _sm_Repo.GetMenus();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = "Error saving data", details = ex.Message });
            }
        }
    }
}
