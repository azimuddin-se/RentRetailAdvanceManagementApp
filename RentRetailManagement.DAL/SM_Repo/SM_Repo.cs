using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Data.Common;
using System.Text;
using System.Threading.Tasks;
using BlazorBootstrap;
using RentRetailManagement.BLL.Entity;
using RentRetailManagement.DAL.IRentRetailManagementRepo;
using Oracle.ManagedDataAccess.Client;
using System.Security.Cryptography.X509Certificates;
using Oracle.ManagedDataAccess.Types;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Collections.Specialized.BitVector32;

namespace RentRetailManagement.DAL.SM_Repo
{
    public class SM_Repo : ISM_Repo
    {
        private readonly DataAccessManager _dataAccessManager;
        public SM_Repo(DataAccessManager dataAccessManager)
        {
            _dataAccessManager = dataAccessManager;
        }
        public List<SM_MenuTree> GetMenus()
        {
            var list = new List<SM_MenuTree>
            {
                new SM_MenuTree
                {
                    Id = 1,
                    ModuleId = 1,
                    ModuleName = "RentRetail",
                    TextEng = "Showroom Profile",
                    Url = "/showroom-profile",
                    ParentId = null,
                    OrderColumn = 1,
                    Icon = IconName.Shop
                }
                //new SM_MenuTree
                //{
                //    Id = 2,
                //    ModuleId = 1,
                //    ModuleName = "RentRetail",
                //    TextEng = "Ownership Information",
                //    Url = "/landlord-info",
                //    ParentId = null,
                //    OrderColumn = 2,
                //    Icon = IconName.PersonBadge
                //},
            };
            return list;
        }
        public SM_ShowroomProfile SaveShowroomProfileData(SM_ShowroomProfile showroomProfile)
        {
            var dbCommand = _dataAccessManager.GetDBCommand(true, IsolationLevel.ReadCommitted, "ConnStr");
            try
            {
                dbCommand.Parameters.Clear();
                string action = string.Empty;

                if (showroomProfile.isAdd == true)
                {
                    action = "I";
                }
                else if (showroomProfile.isOld == true && showroomProfile.isDelete == false)
                {
                    action = "U";
                }
                else if (showroomProfile.isOld == true && showroomProfile.isDelete == true)
                {
                    action = "D";
                }
                var parameters = new List<OracleParameter>
                    {
                        new OracleParameter("P_FLAG", OracleDbType.Varchar2, action, ParameterDirection.Input),
                        new OracleParameter("P_SROOM_ID", OracleDbType.Varchar2, showroomProfile.ShowroomId, ParameterDirection.Input),
                        new OracleParameter("P_NAME", OracleDbType.NVarchar2, showroomProfile.ShowroomName, ParameterDirection.Input),
                        new OracleParameter("P_DISTRICT", OracleDbType.Varchar2, showroomProfile.District, ParameterDirection.Input),
                        new OracleParameter("P_THANA", OracleDbType.Varchar2, showroomProfile.Thana, ParameterDirection.Input),
                        new OracleParameter("P_AREA", OracleDbType.Varchar2, showroomProfile.Area, ParameterDirection.Input),
                        new OracleParameter("P_ADDRESS", OracleDbType.NVarchar2, showroomProfile.FullAddress, ParameterDirection.Input),
                        new OracleParameter("P_OPENINGDATE", OracleDbType.Date, showroomProfile.OpeningDate, ParameterDirection.Input),
                        new OracleParameter("P_BUSINESSTYPE", OracleDbType.Varchar2, showroomProfile.BusinessType, ParameterDirection.Input),
                        new OracleParameter("P_FLOORSPACESQFT", OracleDbType.Decimal, showroomProfile.FloorSpaceSqFt, ParameterDirection.Input),
                        new OracleParameter("P_NUMBEROFFLOORS", OracleDbType.Int32, showroomProfile.NumberOfFloors, ParameterDirection.Input),
                        new OracleParameter("P_TOTALSQFT", OracleDbType.Decimal, showroomProfile.TotalSquareFeet, ParameterDirection.Input),
                        new OracleParameter("P_AVGFOOTFALL", OracleDbType.Int32, showroomProfile.AverageDailyFootfall, ParameterDirection.Input),
                        new OracleParameter("P_NEARBYLANDMARK", OracleDbType.NVarchar2, showroomProfile.NearbyLandmark, ParameterDirection.Input),
                        new OracleParameter("P_MARKETGEOLOCATION", OracleDbType.Varchar2, showroomProfile.MarketGeoLocation, ParameterDirection.Input),
                        new OracleParameter("P_AGREEMENTSTARTDATE", OracleDbType.Date, showroomProfile.AgreementStartDate, ParameterDirection.Input),
                        new OracleParameter("P_AGREEMENTENDDATE", OracleDbType.Date, showroomProfile.AgreementEndDate, ParameterDirection.Input),
                        new OracleParameter("P_RENTALAGREEMENTCOPY", OracleDbType.NVarchar2, showroomProfile.RentalAgreementCopyPath, ParameterDirection.Input),
                        new OracleParameter("P_RENEWALEXPIRYDATE", OracleDbType.Date, showroomProfile.RenewalExpiryDate, ParameterDirection.Input),
                        new OracleParameter("P_NOTICEPERIODMONTHS", OracleDbType.Int32, showroomProfile.NoticePeriodMonths, ParameterDirection.Input),
                        new OracleParameter("P_RENTESCALATIONCLAUSE", OracleDbType.NVarchar2, showroomProfile.RentEscalationClause, ParameterDirection.Input),
                        new OracleParameter("P_ADVANCEAGREEMENTRENT", OracleDbType.Decimal, showroomProfile.AdvanceAgreementRent, ParameterDirection.Input),
                        new OracleParameter("P_ISAPPROVEDBYHOD", OracleDbType.Int32, showroomProfile.IsApprovedByHOD, ParameterDirection.Input),
                        new OracleParameter("P_DEVELOPMENTCOST", OracleDbType.Decimal, showroomProfile.DevelopmentCost, ParameterDirection.Input),
                        new OracleParameter("P_CONTACTEMAIL", OracleDbType.Varchar2, showroomProfile.ContactEmail, ParameterDirection.Input),
                        new OracleParameter("P_PAYMENTFREQUENCY", OracleDbType.Varchar2, showroomProfile.PaymentFrequency, ParameterDirection.Input),
                        new OracleParameter("P_PAYMENTEVENT", OracleDbType.Varchar2, showroomProfile.PaymentEvent, ParameterDirection.Input),
                        new OracleParameter("P_MONTHLYRENTAMOUNT", OracleDbType.Varchar2, showroomProfile.escalationClause.MonthlyRentAmount, ParameterDirection.Input),
                        new OracleParameter("P_ADJUSTMENTFROMADVANCE", OracleDbType.Varchar2, showroomProfile.escalationClause.AdjustmentFromAdvance, ParameterDirection.Input),
                        new OracleParameter("P_NETPAYABLE", OracleDbType.Varchar2, showroomProfile.escalationClause.NetPayable, ParameterDirection.Input),
                        new OracleParameter("P_RENTINCREMENTAFTERMONTH", OracleDbType.Varchar2, showroomProfile.escalationClause.RentIncrementAfterMonth, ParameterDirection.Input),
                        new OracleParameter("P_INCREMENTAMOUNT", OracleDbType.Varchar2, showroomProfile.escalationClause.IncrementAmount, ParameterDirection.Input),
                        new OracleParameter("P_INCREMENTALTOTALAMT", OracleDbType.Varchar2, showroomProfile.escalationClause.IncrementalTotalAmount, ParameterDirection.Input),
                        new OracleParameter("P_CREATEDBY", OracleDbType.Varchar2, showroomProfile.CreatedBy, ParameterDirection.Input),
                        new OracleParameter("P_ISACTIVE", OracleDbType.Varchar2, showroomProfile.IsActive, ParameterDirection.Input),
                        new OracleParameter("P_UPDATEDBY", OracleDbType.Varchar2, showroomProfile.UpdatedBy, ParameterDirection.Input)

                    };
                _dataAccessManager.ExecuteNonQuery(dbCommand, "PAYSPACE.SM_SHOWROOM_PROFILE_CRUD", CommandType.StoredProcedure, parameters);
                //showroomProfile.ShowroomId = (parameters.First(p => p.ParameterName == "P_ID").Value).ToString();
                if ((showroomProfile.propertyOwnerList.Count > 0) && (!string.IsNullOrEmpty(showroomProfile.ShowroomId)))
                {
                    showroomProfile.propertyOwnerList = SavePropertyOwnerList(showroomProfile.propertyOwnerList, showroomProfile.ShowroomId, dbCommand);
                }
                showroomProfile.MarkOld();

                dbCommand.Transaction.Commit();
            }
            catch (Exception ex)
            {
                dbCommand.Transaction.Rollback();
            }
            _dataAccessManager.Terminate(dbCommand);
            return showroomProfile;
        }
        public List<SM_PropertyOwnerInfo> SavePropertyOwnerList(List<SM_PropertyOwnerInfo> _PropertyOwnerInfoList, string ShowroomId, DbCommand dbCommand)
        {
            //var dbCommand = _dataAccessManager.GetDBCommand(true, IsolationLevel.ReadCommitted, "ConnStr");
            try
            {
                foreach (var propertyOwnerInfo in _PropertyOwnerInfoList)
                {
                    dbCommand.Parameters.Clear();
                    string action = string.Empty;

                    if (propertyOwnerInfo.isAdd == true)
                    {
                        action = "I";
                    }
                    else if (propertyOwnerInfo.isOld == true && propertyOwnerInfo.isDelete == false)
                    {
                        action = "U";
                    }
                    else if (propertyOwnerInfo.isOld == true && propertyOwnerInfo.isDelete == true)
                    {
                        action = "D";
                    }
                    var parameters = new List<OracleParameter>
                    {
                        new OracleParameter("p_action", OracleDbType.Varchar2, action, ParameterDirection.Input), // Insert
                        new OracleParameter("p_id", OracleDbType.Varchar2, propertyOwnerInfo.Id, ParameterDirection.Input),
                        new OracleParameter("p_showroomid", OracleDbType.Varchar2, ShowroomId, ParameterDirection.Input),
                        new OracleParameter("p_propertyownername", OracleDbType.NVarchar2, propertyOwnerInfo.PropertyOwnerName, ParameterDirection.Input),
                        new OracleParameter("p_contactnumber", OracleDbType.Varchar2, propertyOwnerInfo.ContactNumber, ParameterDirection.Input),
                        new OracleParameter("p_nid", OracleDbType.Varchar2, propertyOwnerInfo.NIDOrTIN, ParameterDirection.Input),
                        new OracleParameter("P_CREATEDBY", OracleDbType.Varchar2, propertyOwnerInfo.CreatedBy, ParameterDirection.Input),
                        new OracleParameter("P_ISACTIVE", OracleDbType.Varchar2, propertyOwnerInfo.IsActive, ParameterDirection.Input),
                        new OracleParameter("P_UPDATEDBY", OracleDbType.Varchar2, propertyOwnerInfo.UpdatedBy, ParameterDirection.Input)
                    };
                    // Execute stored procedure
                    _dataAccessManager.ExecuteNonQuery(dbCommand, "PAYSPACE.SM_PROPERTY_OWNER_INFO_CRUD", CommandType.StoredProcedure, parameters);
                    propertyOwnerInfo.MarkOld();
                }
            }
            catch (Exception ex)
            {

            }
            return _PropertyOwnerInfoList;
        }
        public List<SM_PaymentInfo> SavePaymentInfoList(List<SM_PaymentInfo> paymentInfoList, string showroomid)
        {
            var dbCommand = _dataAccessManager.GetDBCommand(true, IsolationLevel.ReadCommitted, "ConnStr");
            try
            {
                foreach (var paymentInfo in paymentInfoList)
                {
                    dbCommand.Parameters.Clear();
                    string action = string.Empty;

                    if (paymentInfo.isAdd == true)
                    {
                        action = "I";
                    }
                    else if (paymentInfo.isOld == true && paymentInfo.isDelete == false)
                    {
                        action = "U";
                    }
                    else if (paymentInfo.isOld == true && paymentInfo.isDelete == true)
                    {
                        action = "D";
                    }
                    var parameters = new List<OracleParameter>
                        {
                            new OracleParameter("p_action", OracleDbType.Varchar2, action, ParameterDirection.Input),
                            new OracleParameter("p_id", OracleDbType.Varchar2, paymentInfo.Id ?? (object)DBNull.Value, ParameterDirection.Input),
                            new OracleParameter("p_showroomid", OracleDbType.Int32, showroomid ?? (object)DBNull.Value, ParameterDirection.Input),
                            new OracleParameter("p_accounttype", OracleDbType.Int32, paymentInfo.AccountType ?? (object)DBNull.Value, ParameterDirection.Input),
                            new OracleParameter("p_accountname", OracleDbType.Varchar2, paymentInfo.AccountName ?? (object)DBNull.Value, ParameterDirection.Input),
                            new OracleParameter("p_branchname", OracleDbType.Varchar2, paymentInfo.BranchName ?? (object)DBNull.Value, ParameterDirection.Input),
                            new OracleParameter("p_bankname", OracleDbType.Varchar2, paymentInfo.BankName ?? (object)DBNull.Value, ParameterDirection.Input),
                            new OracleParameter("p_accountnumber", OracleDbType.Varchar2, paymentInfo.BankAccountNumber ?? (object)DBNull.Value, ParameterDirection.Input),
                            new OracleParameter("p_routingnumber", OracleDbType.Varchar2, paymentInfo.RoutingNumber ?? (object)DBNull.Value, ParameterDirection.Input),
                            new OracleParameter("p_note", OracleDbType.Varchar2, paymentInfo.Note ?? (object)DBNull.Value, ParameterDirection.Input),
                            new OracleParameter("p_contactno", OracleDbType.Varchar2, paymentInfo.BNKPAYMContactNo ?? (object)DBNull.Value, ParameterDirection.Input),
                            new OracleParameter("p_rentallocationpercent", OracleDbType.Varchar2, paymentInfo.RentAllocationPercent?.ToString() ?? (object)DBNull.Value, ParameterDirection.Input),
                            new OracleParameter("P_CREATEDBY", OracleDbType.Varchar2, paymentInfo.CreatedBy, ParameterDirection.Input),
                            new OracleParameter("P_ISACTIVE", OracleDbType.Varchar2, paymentInfo.IsActive, ParameterDirection.Input),
                            new OracleParameter("P_UPDATEDBY", OracleDbType.Varchar2, paymentInfo.UpdatedBy, ParameterDirection.Input)
                        };

                    _dataAccessManager.ExecuteNonQuery(dbCommand, "PAYSPACE.SM_PAYMENTINFO_CRUD", CommandType.StoredProcedure, parameters);

                    paymentInfo.MarkOld();
                }
                dbCommand.Transaction.Commit();
            }
            catch (Exception ex)
            {
                dbCommand.Transaction.Rollback();
            }
            finally
            {
                _dataAccessManager.Terminate(dbCommand);
            }
            return paymentInfoList;
        }
        public List<SM_UploadedFile> SaveUploadFileList(List<SM_UploadedFile> _UploadedFileList, string showroomid)
        {
            var dbCommand = _dataAccessManager.GetDBCommand(true, IsolationLevel.ReadCommitted, "ConnStr");
            try
            {
                foreach (var uploadFile in _UploadedFileList)
                {
                    dbCommand.Parameters.Clear();
                    string action = string.Empty;

                    if (uploadFile.isAdd == true)
                    {
                        action = "I";
                    }
                    else if (uploadFile.isOld == true && uploadFile.isDelete == false)
                    {
                        action = "U";
                    }
                    else if (uploadFile.isOld == true && uploadFile.isDelete == true)
                    {
                        action = "D";
                    }
                    var parameters = new List<OracleParameter>
                    {
                        new OracleParameter("p_action", OracleDbType.Varchar2, action, ParameterDirection.Input),
                        new OracleParameter("p_id", OracleDbType.Varchar2, uploadFile.Id ?? (object)DBNull.Value, ParameterDirection.Input),
                        new OracleParameter("p_showroomid", OracleDbType.Varchar2, showroomid ?? (object)DBNull.Value, ParameterDirection.Input),
                        new OracleParameter("p_filename", OracleDbType.Varchar2, uploadFile.FileName ?? (object)DBNull.Value, ParameterDirection.Input),
                        new OracleParameter("p_filepath", OracleDbType.Varchar2, uploadFile.FilePath ?? (object)DBNull.Value, ParameterDirection.Input),
                        new OracleParameter("p_categoryid", OracleDbType.Varchar2, uploadFile.Category ?? (object)DBNull.Value, ParameterDirection.Input),
                        new OracleParameter("P_CREATEDBY", OracleDbType.Varchar2, uploadFile.CreatedBy, ParameterDirection.Input),
                        new OracleParameter("P_ISACTIVE", OracleDbType.Varchar2, uploadFile.IsActive, ParameterDirection.Input),
                        new OracleParameter("P_UPDATEDBY", OracleDbType.Varchar2, uploadFile.UpdatedBy, ParameterDirection.Input)
                    };
                    _dataAccessManager.ExecuteNonQuery(dbCommand, "PAYSPACE.SM_UPLOADFILE_CRUD", CommandType.StoredProcedure, parameters);
                    uploadFile.MarkOld();
                }
                dbCommand.Transaction.Commit();
            }
            catch (Exception ex)
            {
                dbCommand.Transaction.Rollback();
            }
            finally
            {
                _dataAccessManager.Terminate(dbCommand);
            }
            return _UploadedFileList;
        }
        public List<SM_UserInfo> SaveUserInfoList(List<SM_UserInfo> userInfoList, string showroomId)
        {
            var dbCommand = _dataAccessManager.GetDBCommand(true, IsolationLevel.ReadCommitted, "ConnStr");
            try
            {
                foreach (var user in userInfoList)
                {
                    dbCommand.Parameters.Clear();
                    string action = string.Empty;

                    if (user.isAdd == true)
                    {
                        action = "I";
                    }
                    else if (user.isOld == true && user.isDelete == false)
                    {
                        action = "U";
                    }
                    else if (user.isOld == true && user.isDelete == true)
                    {
                        action = "D";
                    }
                    var parameters = new List<OracleParameter>
                    {
                        new OracleParameter("p_action", OracleDbType.Varchar2, action, ParameterDirection.Input),
                        new OracleParameter("p_id", OracleDbType.Int32, user.Id, ParameterDirection.Input),
                        new OracleParameter("p_showroomid", OracleDbType.Int32, showroomId, ParameterDirection.Input),
                        new OracleParameter("p_showroomcode", OracleDbType.Varchar2, user.ShowroomCode ?? (object)DBNull.Value, ParameterDirection.Input),
                        new OracleParameter("p_partycode", OracleDbType.Varchar2, user.PartyCode ?? (object)DBNull.Value, ParameterDirection.Input),
                        new OracleParameter("p_contactperson", OracleDbType.Varchar2, user.ContactPerson ?? (object)DBNull.Value, ParameterDirection.Input),
                        new OracleParameter("p_contactnumber", OracleDbType.Varchar2, user.UserContactNumber ?? (object)DBNull.Value, ParameterDirection.Input),
                        new OracleParameter("p_email", OracleDbType.Varchar2, user.UserContactEmail ?? (object)DBNull.Value, ParameterDirection.Input),
                        new OracleParameter("p_bunit", OracleDbType.Varchar2, user.BusinessUnit ?? (object)DBNull.Value, ParameterDirection.Input),
                        new OracleParameter("p_paymenttype", OracleDbType.Varchar2, user.PaymentType ?? (object)DBNull.Value, ParameterDirection.Input),
                        new OracleParameter("p_paymenttypename", OracleDbType.Varchar2, user.PaymentTypeName ?? (object)DBNull.Value, ParameterDirection.Input),
                        new OracleParameter("p_showroomsize", OracleDbType.Varchar2, user.ShowroomSize?.ToString() ?? (object)DBNull.Value, ParameterDirection.Input),
                        new OracleParameter("p_numberofemployees", OracleDbType.Varchar2, user.NumberOfEmployees?.ToString() ?? (object)DBNull.Value, ParameterDirection.Input),
                        new OracleParameter("p_paymentallocationpercent", OracleDbType.Varchar2, user.UserPaymentAllocationPercent?.ToString() ?? (object)DBNull.Value, ParameterDirection.Input),
                        new OracleParameter("p_locationcode", OracleDbType.Varchar2, user.ERPLocationCode ?? (object)DBNull.Value, ParameterDirection.Input),
                        new OracleParameter("p_remarks", OracleDbType.Varchar2, user.UserInfoRemarks ?? (object)DBNull.Value, ParameterDirection.Input),
                        new OracleParameter("p_payeebank", OracleDbType.Varchar2, user.PayeeBank ?? (object)DBNull.Value, ParameterDirection.Input),
                        new OracleParameter("P_CREATEDBY", OracleDbType.Varchar2, user.CreatedBy, ParameterDirection.Input),
                        new OracleParameter("P_ISACTIVE", OracleDbType.Varchar2, user.IsActive, ParameterDirection.Input),
                        new OracleParameter("P_UPDATEDBY", OracleDbType.Varchar2, user.UpdatedBy, ParameterDirection.Input)
                    };

                    _dataAccessManager.ExecuteNonQuery(dbCommand, "PAYSPACE.SM_USER_INFO_CRUD", CommandType.StoredProcedure, parameters);

                    // mark record as existing after save
                    user.MarkOld();

                }
                dbCommand.Transaction.Commit();
            }
            catch (Exception ex)
            {
                dbCommand.Transaction.Rollback();
                throw; // optional: rethrow for upper layer handling
            }
            finally
            {
                _dataAccessManager.Terminate(dbCommand);
            }

            return userInfoList;
        }
        public async Task<SM_ShowroomProfile> GetShowroomProfileById(string showroomId)
        {
            SM_ShowroomProfile profile = new SM_ShowroomProfile();

            try
            {
                // Create database command
                var dbCommand = _dataAccessManager.GetDBCommand(false, IsolationLevel.ReadCommitted, "ConnStr");

                // Define parameters
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_ACTION", OracleDbType.NVarchar2, "shprofile", ParameterDirection.Input),
                    new OracleParameter("P_ID", OracleDbType.NVarchar2, showroomId, ParameterDirection.Input),
                    new OracleParameter("P_RESULT", OracleDbType.RefCursor, DBNull.Value, ParameterDirection.Output)
                };

                // Execute reader
                using (DbDataReader dr = _dataAccessManager.ExecuteReader(dbCommand, "PAYSPACE.SM_GET_SHOWROOM_PROFILE_BY_ID", CommandType.StoredProcedure, parameters))
                {
                    while (dr.Read())
                    {
                        profile.ShowroomId = dr["SROOMID"]?.ToString();
                        profile.ShowroomName = dr["SNAME"]?.ToString();
                        profile.District = dr["DISTRICT"]?.ToString();
                        profile.Thana = dr["THANA"]?.ToString();
                        profile.Area = dr["AREA"]?.ToString();
                        profile.FullAddress = dr["ADDRESS"]?.ToString();
                        profile.OpeningDate = dr["OPENINGDATE"] == DBNull.Value ? null : Convert.ToDateTime(dr["OPENINGDATE"]);
                        profile.BusinessType = dr["BUSINESSTYPE"]?.ToString();
                        profile.FloorSpaceSqFt = dr["FLOORSPACESQFT"] == DBNull.Value ? null : Convert.ToDouble(dr["FLOORSPACESQFT"]);
                        profile.NumberOfFloors = dr["NUMBEROFFLOORS"] == DBNull.Value ? null : Convert.ToInt32(dr["NUMBEROFFLOORS"]);
                        profile.TotalSquareFeet = dr["TOTALSQFT"] == DBNull.Value ? null : Convert.ToDouble(dr["TOTALSQFT"]);
                        profile.AverageDailyFootfall = dr["AVERAGEDAILYFOOTFALL"] == DBNull.Value ? null : Convert.ToInt32(dr["AVERAGEDAILYFOOTFALL"]);
                        profile.NearbyLandmark = dr["NEARBYLANDMARK"]?.ToString();
                        profile.MarketGeoLocation = dr["MARKETGEOLOCATION"]?.ToString();
                        profile.AgreementStartDate = dr["AGREEMENTSTARTDATE"] == DBNull.Value ? null : Convert.ToDateTime(dr["AGREEMENTSTARTDATE"]);
                        profile.AgreementEndDate = dr["AGREEMENTENDDATE"] == DBNull.Value ? null : Convert.ToDateTime(dr["AGREEMENTENDDATE"]);
                        profile.RentalAgreementCopyPath = dr["RENTALAGREEMENTCOPYPATH"]?.ToString();
                        profile.RenewalExpiryDate = dr["RENEWALEXPIRYDATE"] == DBNull.Value ? null : Convert.ToDateTime(dr["RENEWALEXPIRYDATE"]);
                        profile.NoticePeriodMonths = dr["NOTICEPERIODMONTHS"] == DBNull.Value ? null : Convert.ToInt32(dr["NOTICEPERIODMONTHS"]);
                        profile.RentEscalationClause = dr["RENTESCALATIONCLAUSE"]?.ToString();
                        profile.AdvanceAgreementRent = dr["ADVANCEAGREEMENTRENT"] == DBNull.Value ? null : Convert.ToDecimal(dr["ADVANCEAGREEMENTRENT"]);
                        profile.IsApprovedByHOD = dr["ISAPPROVEDBYHOD"] != DBNull.Value && Convert.ToInt32(dr["ISAPPROVEDBYHOD"]) == 1;
                        profile.DevelopmentCost = dr["DEVELOPMENTCOST"] == DBNull.Value ? null : Convert.ToDecimal(dr["DEVELOPMENTCOST"]);
                        profile.ContactEmail = dr["CONTACTEMAIL"]?.ToString();
                        profile.PaymentFrequency = dr["PAYMENTFREQUENCY"]?.ToString();
                        profile.PaymentEvent = dr["PAYMENTEVENT"]?.ToString();
                        profile.escalationClause.MonthlyRentAmount = dr["MONTHLYRENTAMOUNT"]?.ToString();
                        profile.escalationClause.AdjustmentFromAdvance = dr["ADJUSTMENTFROMADVANCE"]?.ToString();
                        profile.escalationClause.NetPayable = dr["NETPAYABLE"]?.ToString();
                        profile.escalationClause.RentIncrementAfterMonth = dr["RENTINCREMENTAFTERMONTH"]?.ToString();
                        profile.escalationClause.IncrementAmount = dr["INCREMENTAMOUNT"]?.ToString();
                        profile.escalationClause.IncrementalTotalAmount = dr["INCREMENTALTOTALAMOUNT"]?.ToString();
                        profile.IsActive = Convert.ToInt32(dr["ISACTIVE"]?.ToString());
                        if (!string.IsNullOrEmpty(profile.ShowroomId))
                        {
                            profile.propertyOwnerList = await GetPropertyOwnerListByShowroomId(profile.ShowroomId, dbCommand);
                            profile.paymentInfoList = await GetPaymentInfoList(profile.ShowroomId, dbCommand);
                            profile.userInfoList = await GetUserInfoList(profile.ShowroomId, dbCommand);
                            profile.uploadedFileList = await GetUploadedFileList(profile.ShowroomId, dbCommand);

                        }
                        profile.MarkOld();
                    }
                }

                // Terminate connection
                _dataAccessManager.Terminate(dbCommand);
            }
            catch (Exception ex)
            {
                // TODO: log or handle exception
                Console.WriteLine($"Error fetching showroom profile: {ex.Message}");
            }

            return profile;
        }
        public async Task<List<SM_PropertyOwnerInfo>> GetPropertyOwnerListByShowroomId(string showroomId, DbCommand dbCommand)
        {
            List<SM_PropertyOwnerInfo> propertyOwnerList = new List<SM_PropertyOwnerInfo>();

            try
            {
                // Create the DB command using the same pattern
                //var dbCommand = _dataAccessManager.GetDBCommand(false, IsolationLevel.ReadCommitted, "ConnStr");

                // Define Oracle parameters
                dbCommand.Parameters.Clear();
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_ACTION", OracleDbType.NVarchar2, "propertyowner", ParameterDirection.Input),
                    new OracleParameter("P_ID", OracleDbType.Decimal, showroomId, ParameterDirection.Input),
                    new OracleParameter("P_RESULT", OracleDbType.RefCursor, DBNull.Value, ParameterDirection.Output)
                };

                // Execute reader
                using (DbDataReader dr = _dataAccessManager.ExecuteReader(dbCommand, "PAYSPACE.SM_GET_SHOWROOM_PROFILE_BY_ID", CommandType.StoredProcedure, parameters))
                {
                    while (dr.Read())
                    {
                        SM_PropertyOwnerInfo owner = new SM_PropertyOwnerInfo
                        {
                            Id = dr["ID"]?.ToString(),
                            ShowRoomId = dr["SHOWROOMID"]?.ToString(),
                            PropertyOwnerName = dr["PROPERTYOWNERNAME"]?.ToString(),
                            ContactNumber = dr["CONTACTNUMBER"]?.ToString(),
                            NIDOrTIN = dr["NID"]?.ToString(),
                            IsActive = Convert.ToInt32(dr["ISACTIVE"]?.ToString())
                        };

                        owner.MarkOld(); // optional, if your ModelBase uses this for state tracking

                        propertyOwnerList.Add(owner);
                    }
                }

                // Close DB connection
                //_dataAccessManager.Terminate(dbCommand);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching property owners: {ex.Message}");
                // You can add logging here if needed
            }

            return propertyOwnerList;
        }
        public async Task<List<SM_PaymentInfo>> GetPaymentInfoList(string showroomId, DbCommand dbCommand)
        {
            List<SM_PaymentInfo> paymentInfoList = new List<SM_PaymentInfo>();
            try
            {
                dbCommand = _dataAccessManager.GetDBCommand(false, IsolationLevel.ReadCommitted, "ConnStr");
                dbCommand.Parameters.Clear();
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_ACTION", OracleDbType.NVarchar2, "paymentinfo", ParameterDirection.Input),
                    new OracleParameter("P_ID", OracleDbType.Int32, showroomId, ParameterDirection.Input),
                    new OracleParameter("P_RESULT", OracleDbType.RefCursor, DBNull.Value, ParameterDirection.Output)
                };

                using (DbDataReader dr = _dataAccessManager.ExecuteReader(dbCommand, "PAYSPACE.SM_GET_SHOWROOM_PROFILE_BY_ID", CommandType.StoredProcedure, parameters))
                {
                    while (dr.Read())
                    {
                        SM_PaymentInfo paymentInfo = new SM_PaymentInfo();

                        paymentInfo.Id = dr["ID"]?.ToString();
                        paymentInfo.ShowroomId = dr["SHOWROOMID"]?.ToString();
                        paymentInfo.AccountType = dr["ACCOUNTTYPE"]?.ToString();
                        paymentInfo.AccountName = dr["ACCOUNTNAME"]?.ToString();
                        paymentInfo.BranchName = dr["BRANCHNAME"]?.ToString();
                        paymentInfo.BankName = dr["BANKNAME"]?.ToString();
                        paymentInfo.BankAccountNumber = dr["ACCOUNTNUMBER"]?.ToString();
                        paymentInfo.RoutingNumber = dr["ROUTINGNUMBER"]?.ToString();
                        paymentInfo.Note = dr["NOTE"]?.ToString();
                        paymentInfo.BNKPAYMContactNo = dr["CONTACTNO"]?.ToString();
                        paymentInfo.IsActive = Convert.ToInt32(dr["ISACTIVE"]?.ToString());

                        if (dr["RENTALLOCATIONPERCENT"] != DBNull.Value)
                            paymentInfo.RentAllocationPercent = Convert.ToDecimal(dr["RENTALLOCATIONPERCENT"]);
                        paymentInfo.MarkOld();
                        paymentInfoList.Add(paymentInfo);
                    }
                }

                //_dataAccessManager.Terminate(dbCommand);
            }
            catch (Exception ex)
            {
                // Consider logging the exception
                Console.WriteLine("Error fetching payment info: " + ex.Message);
            }

            return paymentInfoList;
        }
        public async Task<List<SM_UserInfo>> GetUserInfoList(string showroomId, DbCommand dbCommand)
        {
            List<SM_UserInfo> userInfoList = new List<SM_UserInfo>();
            try
            {
                dbCommand = _dataAccessManager.GetDBCommand(false, IsolationLevel.ReadCommitted, "ConnStr");
                dbCommand.Parameters.Clear();
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_ACTION", OracleDbType.NVarchar2, "userinfo", ParameterDirection.Input),
                    new OracleParameter("P_ID", OracleDbType.Int32, showroomId, ParameterDirection.Input),
                    new OracleParameter("P_RESULT", OracleDbType.RefCursor, DBNull.Value, ParameterDirection.Output)
                };

                using (DbDataReader dr = _dataAccessManager.ExecuteReader(dbCommand, "PAYSPACE.SM_GET_SHOWROOM_PROFILE_BY_ID", CommandType.StoredProcedure, parameters))
                {
                    while (dr.Read())
                    {
                        SM_UserInfo userInfo = new SM_UserInfo();

                        userInfo.Id = dr["ID"]?.ToString();
                        userInfo.ShowroomId = dr["SHOWROOMID"]?.ToString();
                        userInfo.ShowroomCode = dr["SHOWROOMCODE"]?.ToString();
                        userInfo.PartyCode = dr["PARTYCODE"]?.ToString();
                        userInfo.ContactPerson = dr["CONTACTPERSON"]?.ToString();
                        userInfo.UserContactNumber = dr["CONTACTNUMBER"]?.ToString();
                        userInfo.UserContactEmail = dr["EMAIL"]?.ToString();
                        userInfo.BusinessUnit = dr["BUNIT"]?.ToString();
                        userInfo.PaymentType = dr["PAYMENTTYPE"]?.ToString();
                        userInfo.PaymentTypeName = dr["PAYMENTTYPENAME"]?.ToString();
                        userInfo.ShowroomSize = dr["SHOWROOMSIZE"] != DBNull.Value ? Convert.ToDouble(dr["SHOWROOMSIZE"]) : (double?)null;
                        userInfo.NumberOfEmployees = dr["NUMBEROFEMPLOYEES"] != DBNull.Value ? Convert.ToInt32(dr["NUMBEROFEMPLOYEES"]) : (int?)null;
                        userInfo.UserPaymentAllocationPercent = dr["PAYMENTALLOCATIONPERCENT"] != DBNull.Value ? Convert.ToDouble(dr["PAYMENTALLOCATIONPERCENT"]) : (double?)null;
                        userInfo.ERPLocationCode = dr["LOCATIONCODE"]?.ToString();
                        userInfo.UserInfoRemarks = dr["REMARKS"]?.ToString();
                        userInfo.PayeeBank = dr["PAYEEBANK"]?.ToString();
                        userInfo.IsActive = Convert.ToInt32(dr["ISACTIVE"]?.ToString());
                        userInfo.MarkOld();
                        userInfoList.Add(userInfo);
                    }
                }

                // _dataAccessManager.Terminate(dbCommand);
            }
            catch (Exception ex)
            {
                // Log or handle exception
                Console.WriteLine("Error fetching user info: " + ex.Message);
            }

            return userInfoList;
        }
        public async Task<List<SM_UploadedFile>> GetUploadedFileList(string showroomId, DbCommand dbCommand)
        {
            List<SM_UploadedFile> uploadedFiles = new List<SM_UploadedFile>();
            try
            {
                dbCommand = _dataAccessManager.GetDBCommand(false, IsolationLevel.ReadCommitted, "ConnStr");
                dbCommand.Parameters.Clear();
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_ACTION", OracleDbType.NVarchar2, "uploadfile", ParameterDirection.Input),
                    new OracleParameter("P_ID", OracleDbType.Int32, showroomId, ParameterDirection.Input),
                    new OracleParameter("P_RESULT", OracleDbType.RefCursor, DBNull.Value, ParameterDirection.Output)
                };

                using (DbDataReader dr = _dataAccessManager.ExecuteReader(dbCommand, "PAYSPACE.SM_GET_SHOWROOM_PROFILE_BY_ID", CommandType.StoredProcedure, parameters))
                {
                    while (dr.Read())
                    {
                        SM_UploadedFile file = new SM_UploadedFile();

                        file.Id = dr["ID"]?.ToString();
                        file.ShowroomId = dr["SHOWROOMID"]?.ToString();
                        file.FileName = dr["FILENAME"]?.ToString();
                        file.FilePath = dr["FILEPATH"]?.ToString();
                        file.Category = dr["CATEGORYID"]?.ToString();
                        file.IsActive = Convert.ToInt32(dr["ISACTIVE"]?.ToString());
                        //file.CategoryName = ""; // optional, fill later if you join category table
                        file.MarkOld();
                        uploadedFiles.Add(file);
                    }
                }

                //_dataAccessManager.Terminate(dbCommand);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching uploaded files: " + ex.Message);
            }

            return uploadedFiles;
        }
        public async Task<SM_ShowroomProfile> CheckShowroomId(string showroomId)
        {
            SM_ShowroomProfile showroomProfile = new SM_ShowroomProfile();
            try
            {
                var dbCommand = _dataAccessManager.GetDBCommand(false, IsolationLevel.ReadCommitted, "ConnStr");
                dbCommand.Parameters.Clear();
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_ACTION", OracleDbType.NVarchar2, "chkshroom", ParameterDirection.Input),
                    new OracleParameter("P_ID", OracleDbType.Int32, showroomId, ParameterDirection.Input),
                    new OracleParameter("P_RESULT", OracleDbType.RefCursor, DBNull.Value, ParameterDirection.Output)
                };

                using (DbDataReader dr = _dataAccessManager.ExecuteReader(dbCommand, "PAYSPACE.SM_GET_SHOWROOM_PROFILE_BY_ID", CommandType.StoredProcedure, parameters))
                {
                    while (dr.Read())
                    {


                        showroomProfile.ShowroomId = dr["SROOMID"]?.ToString();
                        showroomProfile.ShowroomName = dr["SNAME"]?.ToString();

                    }
                }

                //_dataAccessManager.Terminate(dbCommand);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching uploaded files: " + ex.Message);
            }

            return showroomProfile;
        }
        public List<District> GetDistrictList()
        {
            List<District> listOfDistrict = new List<District>();
            try
            {
                var dbCommand = _dataAccessManager.GetDBCommand(false, IsolationLevel.ReadCommitted, "HRIS");
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_ACTION", OracleDbType.Varchar2, "district", ParameterDirection.Input),
                    new OracleParameter("P_ID", OracleDbType.Varchar2, DBNull.Value, ParameterDirection.Input),
                    new OracleParameter("P_RESULT", OracleDbType.RefCursor, DBNull.Value, ParameterDirection.Output)
                };
                using (DbDataReader dr = _dataAccessManager.ExecuteReader(dbCommand, "PAYSPACE.SM_GET_SHOWROOM_PROFILE_BY_ID", CommandType.StoredProcedure, parameters))
                {
                    while (dr.Read())
                    {
                        District district = new District();

                        district.Id = dr["ID"].ToString();
                        district.Name = dr["DISTRICTNAME"].ToString();

                        listOfDistrict.Add(district);
                    }
                }
                _dataAccessManager.Terminate(dbCommand);
            }
            catch (Exception ex)
            {

            }
            return listOfDistrict;
        }
        public List<Thana> GetThanaList(int? districtId)
        {
            List<Thana> listOfThana = new List<Thana>();
            try
            {
                var dbCommand = _dataAccessManager.GetDBCommand(false, IsolationLevel.ReadCommitted, "HRIS");
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_ACTION", OracleDbType.Varchar2, "thana", ParameterDirection.Input),
                    new OracleParameter("P_ID", OracleDbType.Varchar2, districtId, ParameterDirection.Input),
                    new OracleParameter("P_RESULT", OracleDbType.RefCursor, DBNull.Value, ParameterDirection.Output)
                };
                using (DbDataReader dr = _dataAccessManager.ExecuteReader(dbCommand, "PAYSPACE.SM_GET_SHOWROOM_PROFILE_BY_ID", CommandType.StoredProcedure, parameters))
                {
                    while (dr.Read())
                    {
                        Thana thana = new Thana();

                        thana.Id = dr["ID"].ToString();
                        thana.Name = dr["THANANAME"].ToString();

                        listOfThana.Add(thana);
                    }
                }
                _dataAccessManager.Terminate(dbCommand);
            }
            catch (Exception ex)
            {

            }
            return listOfThana;
        }
    }
}
