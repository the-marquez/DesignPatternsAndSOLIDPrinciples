
namespace DesignPatternsAndSOLIDPrinciples.Solid.OCP.Accounts
{
    public class AccountEngineer : IAccountService
    {
        public Staff CreateStaff(IApplicant aplicant)
        {
            return new Staff
            {
                FirstName = aplicant.FirstName,
                LastName = aplicant.LastName,
                Email = $"{aplicant.FirstName.ToLower()}.{aplicant.LastName.ToLower()}@engineer.com"
            };
        }
    }
}