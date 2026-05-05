using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JobHubCQRS.Common.Domains
{
    public abstract class DomainEntity<TKey> : IDomainEntity<TKey>
    {
        public required TKey Id { get; set; }
    }
}