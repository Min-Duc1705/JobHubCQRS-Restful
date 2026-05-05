using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JobHubCQRS.Common.Domains
{
    public interface IEntityAuditBase<TKey>:IDomainEntity<TKey>,IAuditable
    {
        
    }
}