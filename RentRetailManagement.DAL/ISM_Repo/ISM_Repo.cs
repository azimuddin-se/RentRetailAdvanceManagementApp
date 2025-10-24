using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RentRetailManagement.BLL.Entity;

namespace RentRetailManagement.DAL.IRentRetailManagementRepo
{
    public interface ISM_Repo
    {
        //save
        public List<SM_MenuTree> GetMenus();
        public SM_ShowroomProfile SaveShowroomProfileData(SM_ShowroomProfile showroomProfile);
        public List<SM_PaymentInfo> SavePaymentInfoList(List<SM_PaymentInfo> paymentInfoList, string showroomid);
        public List<SM_UploadedFile> SaveUploadFileList(List<SM_UploadedFile> _UploadedFileList, string showroomid);
        public List<SM_UserInfo> SaveUserInfoList(List<SM_UserInfo> userInfoList, string showroomId);
        //fetch
        public Task<SM_ShowroomProfile> GetShowroomProfileById(string showroomId);
        public Task<SM_ShowroomProfile> CheckShowroomId(string showroomId);
        public List<District> GetDistrictList();
        public List<Thana> GetThanaList(int? districtId);
        //public Task<List<SM_PropertyOwnerInfo>> GetPropertyOwnerListByShowroomId(string showroomId);
        //public Task<List<SM_PaymentInfo>> GetPaymentInfoList(string showroomId);
        //public Task<List<SM_UserInfo>> GetUserInfoList(string showroomId);
        //public Task<List<SM_UploadedFile>> GetUploadedFileList(string showroomId);
    }
}
