using Azure.Communication;
using Azure.Communication.Identity;
using Microsoft.Extensions.Configuration;
using StudyRooms.Application.Abstractions;
using StudyRooms.Application.Abstractions.Generic;
using StudyRooms.Application.DTOs.Communication;
using StudyRooms.Domain.Entities;

namespace StudyRooms.Infrastracture.Services;

public class AzureCommunicationService : ICommunicationService
{
    private readonly CommunicationIdentityClient _identityClient;
    private readonly IRepository<CommunicationUser> _commUserRepo;
    private readonly IRepository<Room> _roomRepo;

    public AzureCommunicationService(
        IConfiguration config,
        IRepository<CommunicationUser> commUserRepo,
        IRepository<Room> roomRepo)
    {
        var acsConn = config.GetSection("Acs")["ConnectionString"];
        _identityClient = new CommunicationIdentityClient(acsConn);
        _commUserRepo = commUserRepo;
        _roomRepo = roomRepo;
    }

    public async Task<UserTokenResponse> IssueUserTokenForRoomAsync(string applicationUserId, string roomId)
    {
        var room = await _roomRepo.GetAsync(x => x.Id == Guid.Parse(roomId))
                   ?? throw new InvalidOperationException("Room not found");

        var commUser = await _commUserRepo.GetAsync(x => x.ApplicationUserId == applicationUserId);

        if (commUser == null)
        {
            var createResp = await _identityClient.CreateUserAsync();
            commUser = new CommunicationUser
            {
                ApplicationUserId = applicationUserId,
                AzureCommunicationUserId = createResp.Value.Id
            };
            await _commUserRepo.AddAsync(commUser);
            await _commUserRepo.SaveChangesAsync();
        }

        var tokenResp = await _identityClient.GetTokenAsync(
            new CommunicationUserIdentifier(commUser.AzureCommunicationUserId),
            new[] { CommunicationTokenScope.VoIP });

        return new UserTokenResponse
        {
            UserId = commUser.AzureCommunicationUserId,
            Token = tokenResp.Value.Token,
            ExpiresOn = tokenResp.Value.ExpiresOn,
            GroupCallId = room.AzureGroupCallId
        };
    }
}
