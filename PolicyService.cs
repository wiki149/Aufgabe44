using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aufgabe44
{

    public class PolicyService : IPolicyService
    {
        public Task<Policy> AddNewPolicyAsync(Policy newPolicy)
        {
            var policies = new List<Policy>
            {
                new Policy { Id = 1, Name = "Hausversicherung", Premium = 200 },
                new Policy { Id = 2, Name = "KFZ-Versicherung", Premium = 150 }
            };
            policies.Add(newPolicy);
            return newPolicy;
        }

        public Task<IResult> DeletePolicyAsync(int policyId)
        {
            var policies = new List<Policy>
            {
                new Policy { Id = 1, Name = "Hausversicherung", Premium = 200 },
                new Policy { Id = 2, Name = "KFZ-Versicherung", Premium = 150 }
            };
            var policyToDelete = policies.FirstOrDefault(x => x.Id == policyId);
            if (policyToDelete is null)
            {
                return Task.FromResult(Results.NotFound());
            }
            else
            {
                policies.Remove(policyToDelete);
                return Task.FromResult(Results.Ok());
            }
        }

        public Task<List<Policy>> GetAllPoliciesAsync()
        {
            var policies = new List<Policy>
            {
                new Policy { Id = 1, Name = "Hausversicherung", Premium = 200 },
                new Policy { Id = 2, Name = "KFZ-Versicherung", Premium = 150 }
            };
            return policies.ToListAsync();
        }

        public Task<Policy> GetPolicyByIdAsync(int id)
        {
            var policies = new List<Policy>
            {
                new Policy { Id = 1, Name = "Hausversicherung", Premium = 200 },
                new Policy { Id = 2, Name = "KFZ-Versicherung", Premium = 150 }
            };
            var policy = policies.FirstOrDefault(x => x.Id == id);
            return policy;
        }

        public Task<IResult> UpdatePolicyAync(Policy updatedPolicy)
        {
            var policies = new List<Policy>
            {
                new Policy { Id = 1, Name = "Hausversicherung", Premium = 200 },
                new Policy { Id = 2, Name = "KFZ-Versicherung", Premium = 150 }
            };

            var updatePolicy = policies.FirstOrDefault(x => x.Id == updatedPolicy.Id);
            if (updatePolicy is null)
            {
                return Task.FromResult(Results.NotFound());
            }
            else
            {
            updatePolicy.Name = updatedPolicy.Name;
            updatePolicy.Premium = updatedPolicy.Premium;
                return Task.FromResult(Results.Ok());
            }
        }

    }
    
}