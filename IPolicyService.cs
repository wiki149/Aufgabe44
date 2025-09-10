using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aufgabe44
{
    public interface IPolicyService
    {
        Task<List<Policy>> GetAllPoliciesAsync();
        Task<Policy> GetPolicyByIdAsync(int id);
        Task<Policy> AddNewPolicyAsync(Policy policy);

        Task<Policy> UpdatePolicyAync(Policy policy);

        Task<IResult> DeletePolicyAsync(int id);


    }
}