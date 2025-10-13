CREATE PROCEDURE RestoreZeroQuantityProducts
AS
BEGIN
	UPDATE fp
	SET fp.Quantity = p.DefaultQuantity
	FROM FridgeProducts fp
	JOIN Products p ON fp.ProductId = p.Id
	WHERE fp.Quantity = 0
END