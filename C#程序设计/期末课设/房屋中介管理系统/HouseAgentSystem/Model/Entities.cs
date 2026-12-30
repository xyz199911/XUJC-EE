using System;

namespace HouseAgentSystem.Model
{
    /// <summary>Users 表实体：UserId、UserName、Pwd、RealName、Role。</summary>
    public class User
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string Pwd { get; set; }
        public string RealName { get; set; }
        public string Role { get; set; }

        public override string ToString()
        {
            return RealName + "（" + Role + "）";
        }
    }

    /// <summary>House 表实体：房源基本信息。</summary>
    public class House
    {
        public int HouseId { get; set; }
        public string Community { get; set; }
        public string HouseType { get; set; }
        public decimal Area { get; set; }
        public string Floor { get; set; }
        public string Direction { get; set; }
        public decimal Price { get; set; }
        public string RentSell { get; set; }
        public string HouseStatus { get; set; }
        public string Remark { get; set; }
        public string ImgPath { get; set; }
    }

    /// <summary>Customer 表实体：客户需求。</summary>
    public class Customer
    {
        public int CustId { get; set; }
        public string CustName { get; set; }
        public string Phone { get; set; }
        public string WantType { get; set; }
        public decimal? Budget { get; set; }
        public string NeedRemark { get; set; }
    }

    /// <summary>VisitRecord 表实体：带看记录。</summary>
    public class VisitRecord
    {
        public int VisitId { get; set; }
        public int HouseId { get; set; }
        public int CustId { get; set; }
        public int UserId { get; set; }
        public DateTime VisitTime { get; set; }
        public string Remark { get; set; }
    }

    /// <summary>Contract 表实体：成交合同。</summary>
    public class Contract
    {
        public int ContractId { get; set; }
        public int HouseId { get; set; }
        public int CustId { get; set; }
        public int UserId { get; set; }
        public decimal DealPrice { get; set; }
        public DateTime DealDate { get; set; }
        public string Remark { get; set; }
    }

    /// <summary>FollowRecord 表实体：客户跟进记录。</summary>
    public class FollowRecord
    {
        public int FollowId { get; set; }
        public int CustId { get; set; }
        public int UserId { get; set; }
        public DateTime FollowTime { get; set; }
        public string Content { get; set; }
    }

    /// <summary>SysLog 表实体：系统操作日志。</summary>
    public class SysLog
    {
        public int LogId { get; set; }
        public int UserId { get; set; }
        public string OperateType { get; set; }
        public string OperateTable { get; set; }
        public DateTime OperateTime { get; set; }
        public string Detail { get; set; }
    }
}
