
namespace DesignPatternsAndSOLIDPrinciples.Solid.OCP.Accounts
{
    public interface IAccountService
    {
        Staff CreateStaff(IApplicant aplicant);
    }
}