using Application.Features.Auth.Constants;
using Application.Features.OperationClaims.Constants;
using Application.Features.UserOperationClaims.Constants;
using Application.Features.Users.Constants;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NArchitecture.Core.Security.Constants;
using Application.Features.Cards.Constants;
using Application.Features.RealPersons.Constants;
using Application.Features.LegalPersons.Constants;
using Application.Features.Payments.Constants;
using Application.Features.Banks.Constants;
using Application.Features.Branches.Constants;
using Application.Features.Accounts.Constants;
using Application.Features.Debts.Constants;
using Application.Features.Faces.Constants;

namespace Persistence.EntityConfigurations;

public class OperationClaimConfiguration : IEntityTypeConfiguration<OperationClaim>
{
    public void Configure(EntityTypeBuilder<OperationClaim> builder)
    {
        builder.ToTable("OperationClaims").HasKey(oc => oc.Id);

        builder.Property(oc => oc.Id).HasColumnName("Id").IsRequired();
        builder.Property(oc => oc.Name).HasColumnName("Name").IsRequired();
        builder.Property(oc => oc.CreatedDate).HasColumnName("CreatedDate").IsRequired();
        builder.Property(oc => oc.UpdatedDate).HasColumnName("UpdatedDate");
        builder.Property(oc => oc.DeletedDate).HasColumnName("DeletedDate");

        builder.HasQueryFilter(oc => !oc.DeletedDate.HasValue);

        builder.HasData(_seeds);

        builder.HasBaseType((string)null!);
    }

    public static int AdminId => 1;
    private IEnumerable<OperationClaim> _seeds
    {
        get
        {
            yield return new() { Id = AdminId, Name = GeneralOperationClaims.Admin };

            IEnumerable<OperationClaim> featureOperationClaims = getFeatureOperationClaims(AdminId);
            foreach (OperationClaim claim in featureOperationClaims)
                yield return claim;
        }
    }

#pragma warning disable S1854 // Unused assignments should be removed
    private IEnumerable<OperationClaim> getFeatureOperationClaims(int initialId)
    {
        int lastId = initialId;
        List<OperationClaim> featureOperationClaims = new();

        #region Auth
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = AuthOperationClaims.Admin },
                new() { Id = ++lastId, Name = AuthOperationClaims.Read },
                new() { Id = ++lastId, Name = AuthOperationClaims.Write },
                new() { Id = ++lastId, Name = AuthOperationClaims.RevokeToken },
            ]
        );
        #endregion

        #region OperationClaims
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = OperationClaimsOperationClaims.Admin },
                new() { Id = ++lastId, Name = OperationClaimsOperationClaims.Read },
                new() { Id = ++lastId, Name = OperationClaimsOperationClaims.Write },
                new() { Id = ++lastId, Name = OperationClaimsOperationClaims.Create },
                new() { Id = ++lastId, Name = OperationClaimsOperationClaims.Update },
                new() { Id = ++lastId, Name = OperationClaimsOperationClaims.Delete },
            ]
        );
        #endregion

        #region UserOperationClaims
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = UserOperationClaimsOperationClaims.Admin },
                new() { Id = ++lastId, Name = UserOperationClaimsOperationClaims.Read },
                new() { Id = ++lastId, Name = UserOperationClaimsOperationClaims.Write },
                new() { Id = ++lastId, Name = UserOperationClaimsOperationClaims.Create },
                new() { Id = ++lastId, Name = UserOperationClaimsOperationClaims.Update },
                new() { Id = ++lastId, Name = UserOperationClaimsOperationClaims.Delete },
            ]
        );
        #endregion

        #region Users
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = UsersOperationClaims.Admin },
                new() { Id = ++lastId, Name = UsersOperationClaims.Read },
                new() { Id = ++lastId, Name = UsersOperationClaims.Write },
                new() { Id = ++lastId, Name = UsersOperationClaims.Create },
                new() { Id = ++lastId, Name = UsersOperationClaims.Update },
                new() { Id = ++lastId, Name = UsersOperationClaims.Delete },
            ]
        );
        #endregion

        
        #region Cards CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = CardsOperationClaims.Admin },
                new() { Id = ++lastId, Name = CardsOperationClaims.Read },
                new() { Id = ++lastId, Name = CardsOperationClaims.Write },
                new() { Id = ++lastId, Name = CardsOperationClaims.Create },
                new() { Id = ++lastId, Name = CardsOperationClaims.Update },
                new() { Id = ++lastId, Name = CardsOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region RealPersons CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = RealPersonsOperationClaims.Admin },
                new() { Id = ++lastId, Name = RealPersonsOperationClaims.Read },
                new() { Id = ++lastId, Name = RealPersonsOperationClaims.Write },
                new() { Id = ++lastId, Name = RealPersonsOperationClaims.Create },
                new() { Id = ++lastId, Name = RealPersonsOperationClaims.Update },
                new() { Id = ++lastId, Name = RealPersonsOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region LegalPersons CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = LegalPersonsOperationClaims.Admin },
                new() { Id = ++lastId, Name = LegalPersonsOperationClaims.Read },
                new() { Id = ++lastId, Name = LegalPersonsOperationClaims.Write },
                new() { Id = ++lastId, Name = LegalPersonsOperationClaims.Create },
                new() { Id = ++lastId, Name = LegalPersonsOperationClaims.Update },
                new() { Id = ++lastId, Name = LegalPersonsOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region Payments CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = PaymentsOperationClaims.Admin },
                new() { Id = ++lastId, Name = PaymentsOperationClaims.Read },
                new() { Id = ++lastId, Name = PaymentsOperationClaims.Write },
                new() { Id = ++lastId, Name = PaymentsOperationClaims.Create },
                new() { Id = ++lastId, Name = PaymentsOperationClaims.Update },
                new() { Id = ++lastId, Name = PaymentsOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region Banks CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = BanksOperationClaims.Admin },
                new() { Id = ++lastId, Name = BanksOperationClaims.Read },
                new() { Id = ++lastId, Name = BanksOperationClaims.Write },
                new() { Id = ++lastId, Name = BanksOperationClaims.Create },
                new() { Id = ++lastId, Name = BanksOperationClaims.Update },
                new() { Id = ++lastId, Name = BanksOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region Branches CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = BranchesOperationClaims.Admin },
                new() { Id = ++lastId, Name = BranchesOperationClaims.Read },
                new() { Id = ++lastId, Name = BranchesOperationClaims.Write },
                new() { Id = ++lastId, Name = BranchesOperationClaims.Create },
                new() { Id = ++lastId, Name = BranchesOperationClaims.Update },
                new() { Id = ++lastId, Name = BranchesOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region Accounts CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = AccountsOperationClaims.Admin },
                new() { Id = ++lastId, Name = AccountsOperationClaims.Read },
                new() { Id = ++lastId, Name = AccountsOperationClaims.Write },
                new() { Id = ++lastId, Name = AccountsOperationClaims.Create },
                new() { Id = ++lastId, Name = AccountsOperationClaims.Update },
                new() { Id = ++lastId, Name = AccountsOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region Debts CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = DebtsOperationClaims.Admin },
                new() { Id = ++lastId, Name = DebtsOperationClaims.Read },
                new() { Id = ++lastId, Name = DebtsOperationClaims.Write },
                new() { Id = ++lastId, Name = DebtsOperationClaims.Create },
                new() { Id = ++lastId, Name = DebtsOperationClaims.Update },
                new() { Id = ++lastId, Name = DebtsOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region Faces CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = FacesOperationClaims.Admin },
                new() { Id = ++lastId, Name = FacesOperationClaims.Read },
                new() { Id = ++lastId, Name = FacesOperationClaims.Write },
                new() { Id = ++lastId, Name = FacesOperationClaims.Create },
                new() { Id = ++lastId, Name = FacesOperationClaims.Update },
                new() { Id = ++lastId, Name = FacesOperationClaims.Delete },
            ]
        );
        #endregion
        
        return featureOperationClaims;
    }
#pragma warning restore S1854 // Unused assignments should be removed
}
