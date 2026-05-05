using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JobHubCQRS.Common.Domains
{
    public class EntityAuditBase<TKey> : DomainEntity<TKey>, IAuditable
    {
        public DateTimeOffset CreatedDate { get; set; }
        public DateTimeOffset? LastModifiedDate { get; set; }
        public string? CreatedBy { get; set; }
        public string? LastModifiedBy { get; set; }
    }
}