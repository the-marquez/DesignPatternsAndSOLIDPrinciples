
namespace DesignPatternsAndSOLIDPrinciples.Solid.OCP.Accounts
{
    public class AccountCloudEngineer : IAccountService
    {
        public Staff CreateStaff(IApplicant aplicant)
        {
            return new Staff
            {
                FirstName = aplicant.FirstName,
                LastName = aplicant.LastName,
                Email = $"{aplicant.FirstName.ToLower()}.{aplicant.LastName.ToLower()}@cloudengineer.com"
            };
        }
    }
}