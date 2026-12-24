using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class MerchantDefinedFieldsService
{
    private readonly CybersourceTransport _transport;

    internal MerchantDefinedFieldsService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<List<GetMerchantDefinedFieldsDefinitionsResult>>> GetMerchantDefinedFieldsDefinitionsAsync(string referenceType, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MerchantDefinedFieldsApi.GetMerchantDefinedFieldsDefinitions(referenceType, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<List<GetMerchantDefinedFieldsDefinitionsResult>>> CreateMerchantDefinedFieldDefinitionAsync(string referenceType, CreateMerchantDefinedFieldDefinitionRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MerchantDefinedFieldsApi.CreateMerchantDefinedFieldDefinition(referenceType, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<List<GetMerchantDefinedFieldsDefinitionsResult>>> PutMerchantDefinedFieldsDefinitionsAsync(string referenceType, string id, CreateMerchantDefinedFieldDefinitionRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MerchantDefinedFieldsApi.PutMerchantDefinedFieldsDefinitions(referenceType, id, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse> DeleteMerchantDefinedFieldsDefinitionsAsync(string referenceType, string id, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.MerchantDefinedFieldsApi.DeleteMerchantDefinedFieldsDefinitions(referenceType, id, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<List<GetMerchantDefinedFieldsDefinitionsResult>>> GetPblMerchantDefinedFieldsDefinitionsAsync(string referenceType, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MerchantDefinedFieldsApi.GetPblMerchantDefinedFieldsDefinitions(referenceType, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<List<GetMerchantDefinedFieldsDefinitionsResult>>> CreatePblMerchantDefinedFieldDefinitionAsync(string referenceType, CreateMerchantDefinedFieldDefinitionRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MerchantDefinedFieldsApi.CreatePblMerchantDefinedFieldDefinition(referenceType, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<List<GetMerchantDefinedFieldsDefinitionsResult>>> PutPblMerchantDefinedFieldsDefinitionsAsync(string referenceType, string id, CreateMerchantDefinedFieldDefinitionRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MerchantDefinedFieldsApi.PutPblMerchantDefinedFieldsDefinitions(referenceType, id, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse> DeletePblMerchantDefinedFieldsDefinitionsAsync(string referenceType, string id, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.MerchantDefinedFieldsApi.DeletePblMerchantDefinedFieldsDefinitions(referenceType, id, _transport.Headers(requestOptions), cancellationToken));
}
