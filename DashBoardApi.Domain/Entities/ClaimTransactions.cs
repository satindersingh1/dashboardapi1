using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DashBoardApi.Domain.Entities
{
    public class ClaimTransaction
    {
        public int RowNumber { get; set; }
        public decimal Paid { get; set; }
        public decimal Charge { get; set; }
        public decimal PatientResponsibility { get; set; }
        public decimal Adjustment { get; set; }
        public decimal Balance { get; set; }
        public int SampleId { get; set; }
        public string InsurancePatientId { get; set; } = string.Empty;
        public string CheckNo { get; set; } = string.Empty;
        public DateTime? CheckDate { get; set; }
        public int VisitId { get; set; }
        public int ChargeId { get; set; }
        public string InsuranceName { get; set; } = string.Empty;
        public string FinancialClass { get; set; } = string.Empty;
        public string ReferenceLab { get; set; } = string.Empty;
        public string Alias { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string PhysicianSpecialty { get; set; } = string.Empty;
        public string CaseType { get; set; } = string.Empty;
        public string ParentCaseType { get; set; } = string.Empty;
        public DateTime? Dos { get; set; }   // Date of Service
        public string Code { get; set; } = string.Empty;
        public int Unit { get; set; }
        public bool Adjudicated { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public string PrimaryInsuranceName { get; set; } = string.Empty;
        public string PrimaryFinancialClass { get; set; } = string.Empty;
        public int Orders { get; set; }
        public decimal TAllowed { get; set; }
    }
}
