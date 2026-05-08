using ModaApp.Application.Models.Dtos;

namespace ModaApp.Application.Features.Account.Queries;

public sealed record GetForgetPasswordOptionsRequest(string UserName) : IRequest<OperationResult<List<ForgetPasswordOptionDto>>>;
