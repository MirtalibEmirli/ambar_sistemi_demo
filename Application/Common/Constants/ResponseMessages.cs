namespace Application.Common.Constants;

/// <summary>
/// Central registry of message keys. Handlers reference these via
/// <c>nameof(ResponseMessages.Key)</c>; the localization service resolves the
/// key against API/Resources/{az,en,ru}.json for the current culture.
/// The field values are intentionally null — only the field names are used.
/// </summary>
public static class ResponseMessages
{
    // ---- Generic ----------------------------------------------------------
    public static string? RequestIsEmpty;
    public static string? Unauthorized;
    public static string? Forbidden;
    public static string? ValidationError;
    public static string? InternalServerError;
    public static string? OperationSuccessful;

    // ---- Auth -------------------------------------------------------------
    public static string? InvalidCredentials;
    public static string? EmailNotVerified;
    public static string? UserIsInactive;
    public static string? LoginSuccessful;
    public static string? EmailAlreadyExists;
    public static string? PasswordRequired;
    public static string? RoleAlreadyAssigned;
    public static string? RoleAssignedSuccessfully;

    // ---- Warehouse --------------------------------------------------------
    public static string? WarehouseNameRequired;
    public static string? WarehouseCodeRequired;
    public static string? WarehouseAlreadyExists;
    public static string? WarehouseNotFound;
    public static string? WarehouseCreatedSuccessfully;
    public static string? WarehouseUpdatedSuccessfully;
    public static string? WarehouseDeletedSuccessfully;
    public static string? WarehouseRetrievedSuccessfully;
    public static string? WarehousesRetrievedSuccessfully;

    // ---- WarehouseSection -------------------------------------------------
    public static string? WarehouseSectionNameRequired;
    public static string? WarehouseSectionCodeRequired;
    public static string? WarehouseSectionAlreadyExists;
    public static string? WarehouseSectionNotFound;
    public static string? WarehouseSectionCreatedSuccessfully;
    public static string? WarehouseSectionUpdatedSuccessfully;
    public static string? WarehouseSectionDeletedSuccessfully;
    public static string? WarehouseSectionRetrievedSuccessfully;
    public static string? WarehouseSectionsRetrievedSuccessfully;

    // ---- Rack -------------------------------------------------------------
    public static string? RackNameRequired;
    public static string? RackCodeRequired;
    public static string? RackAlreadyExists;
    public static string? RackNotFound;
    public static string? RackCreatedSuccessfully;
    public static string? RackUpdatedSuccessfully;
    public static string? RackDeletedSuccessfully;
    public static string? RackRetrievedSuccessfully;
    public static string? RacksRetrievedSuccessfully;

    // ---- Shelf ------------------------------------------------------------
    public static string? ShelfNameRequired;
    public static string? ShelfCodeRequired;
    public static string? ShelfAlreadyExists;
    public static string? ShelfNotFound;
    public static string? ShelfCreatedSuccessfully;
    public static string? ShelfUpdatedSuccessfully;
    public static string? ShelfDeletedSuccessfully;
    public static string? ShelfRetrievedSuccessfully;
    public static string? ShelvesRetrievedSuccessfully;

    // ---- ProductCategory --------------------------------------------------
    public static string? ProductCategoryNameRequired;
    public static string? ProductCategoryAlreadyExists;
    public static string? ProductCategoryNotFound;
    public static string? ProductCategoryCreatedSuccessfully;
    public static string? ProductCategoryUpdatedSuccessfully;
    public static string? ProductCategoryDeletedSuccessfully;
    public static string? ProductCategoryRetrievedSuccessfully;
    public static string? ProductCategoriesRetrievedSuccessfully;

    // ---- Product ----------------------------------------------------------
    public static string? ProductNameRequired;
    public static string? ProductCodeRequired;
    public static string? ProductAlreadyExists;
    public static string? ProductBarcodeAlreadyExists;
    public static string? ProductNotFound;
    public static string? ProductCreatedSuccessfully;
    public static string? ProductUpdatedSuccessfully;
    public static string? ProductDeletedSuccessfully;
    public static string? ProductRetrievedSuccessfully;
    public static string? ProductsRetrievedSuccessfully;

    // ---- Unit -------------------------------------------------------------
    public static string? UnitNameRequired;
    public static string? UnitAlreadyExists;
    public static string? UnitNotFound;
    public static string? UnitCreatedSuccessfully;
    public static string? UnitUpdatedSuccessfully;
    public static string? UnitDeletedSuccessfully;
    public static string? UnitRetrievedSuccessfully;
    public static string? UnitsRetrievedSuccessfully;

    // ---- Supplier ---------------------------------------------------------
    public static string? SupplierNameRequired;
    public static string? SupplierAlreadyExists;
    public static string? SupplierNotFound;
    public static string? SupplierCreatedSuccessfully;
    public static string? SupplierUpdatedSuccessfully;
    public static string? SupplierDeletedSuccessfully;
    public static string? SupplierRetrievedSuccessfully;
    public static string? SuppliersRetrievedSuccessfully;

    // ---- Stock ------------------------------------------------------------
    public static string? StockAlreadyExists;
    public static string? StockNotFound;
    public static string? StockQuantityInvalid;
    public static string? StockCreatedSuccessfully;
    public static string? StockUpdatedSuccessfully;
    public static string? StockDeletedSuccessfully;
    public static string? StockRetrievedSuccessfully;
    public static string? StocksRetrievedSuccessfully;

    // ---- StockMovement ----------------------------------------------------
    public static string? StockMovementQuantityInvalid;
    public static string? StockMovementNotFound;
    public static string? StockMovementCreatedSuccessfully;
    public static string? StockMovementUpdatedSuccessfully;
    public static string? StockMovementDeletedSuccessfully;
    public static string? StockMovementRetrievedSuccessfully;
    public static string? StockMovementsRetrievedSuccessfully;

    // ---- User -------------------------------------------------------------
    public static string? UserNameRequired;
    public static string? UserEmailRequired;
    public static string? UserNotFound;
    public static string? UserAlreadyExists;
    public static string? UserCreatedSuccessfully;
    public static string? UserUpdatedSuccessfully;
    public static string? UserDeletedSuccessfully;
    public static string? UserRetrievedSuccessfully;
    public static string? UsersRetrievedSuccessfully;

    // ---- Role -------------------------------------------------------------
    public static string? RoleNameRequired;
    public static string? RoleAlreadyExists;
    public static string? RoleNotFound;
    public static string? RoleCreatedSuccessfully;
    public static string? RoleUpdatedSuccessfully;
    public static string? RoleDeletedSuccessfully;
    public static string? RoleRetrievedSuccessfully;
    public static string? RolesRetrievedSuccessfully;
}
