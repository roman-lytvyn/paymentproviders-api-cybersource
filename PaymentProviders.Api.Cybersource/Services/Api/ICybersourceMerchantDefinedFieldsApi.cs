using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourceMerchantDefinedFieldsApi
{
    [Get("/invoicing/v2/{referenceType}/merchantDefinedFields")]
    Task<ApiResponse<List<GetMerchantDefinedFieldsDefinitionsResult>>> GetMerchantDefinedFieldsDefinitions(string referenceType, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/invoicing/v2/{referenceType}/merchantDefinedFields")]
    Task<ApiResponse<List<GetMerchantDefinedFieldsDefinitionsResult>>> CreateMerchantDefinedFieldDefinition(string referenceType, [Body] CreateMerchantDefinedFieldDefinitionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/invoicing/v2/{referenceType}/merchantDefinedFields/{id}")]
    Task<ApiResponse<List<GetMerchantDefinedFieldsDefinitionsResult>>> PutMerchantDefinedFieldsDefinitions(string referenceType, string id, [Body] CreateMerchantDefinedFieldDefinitionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/invoicing/v2/{referenceType}/merchantDefinedFields/{id}")]
    Task<ApiResponse<string>> DeleteMerchantDefinedFieldsDefinitions(string referenceType, string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/ipl/v2/{referenceType}/merchantDefinedFields")]
    Task<ApiResponse<List<GetMerchantDefinedFieldsDefinitionsResult>>> GetPblMerchantDefinedFieldsDefinitions(string referenceType, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/ipl/v2/{referenceType}/merchantDefinedFields")]
    Task<ApiResponse<List<GetMerchantDefinedFieldsDefinitionsResult>>> CreatePblMerchantDefinedFieldDefinition(string referenceType, [Body] CreateMerchantDefinedFieldDefinitionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/ipl/v2/{referenceType}/merchantDefinedFields/{id}")]
    Task<ApiResponse<List<GetMerchantDefinedFieldsDefinitionsResult>>> PutPblMerchantDefinedFieldsDefinitions(string referenceType, string id, [Body] CreateMerchantDefinedFieldDefinitionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/ipl/v2/{referenceType}/merchantDefinedFields/{id}")]
    Task<ApiResponse<string>> DeletePblMerchantDefinedFieldsDefinitions(string referenceType, string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
