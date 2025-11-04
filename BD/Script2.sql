
/*================================================================================
DESCRIPCIÓN GENERAL:
Js_TestDB es una base de datos diseñada para la gestión de usuarios, sucursales, 
monedas y auditoría en un sistema administrativo o ERP ligero. Su estructura 
permite manejar autenticación de usuarios, roles, seguimiento de operaciones 
y soporte multi-moneda en sucursales.
================================================================================*/

INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('United Arab Emirates Dirham', 'AED');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Afghan Afghani', 'AFN');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Albanian Lek', 'ALL');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Armenian Dram', 'AMD');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Angolan Kwanza', 'AOA');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Argentine Peso', 'ARS');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Australian Dollar', 'AUD');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Azerbaijan Manat', 'AZN');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Barbadian Dollar', 'BBD');
INSERT INTO JS_Mn_Money (Noambre, Simbolo) VALUES ('Bangladeshi Taka', 'BDT');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Bulgarian Lev', 'BGN');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Bahraini Dinar', 'BHD');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Brazilian Real', 'BRL');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Canadian Dollar', 'CAD');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Swiss Franc', 'CHF');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('China Yuan Renminbi', 'CNY');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Colombian Peso', 'COP');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Czech Koruna', 'CZK');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Danish Krone', 'DKK');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Dominican Peso', 'DOP');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Egyptian Pound', 'EGP');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Euro', 'EUR');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Fijian Dollar', 'FJD');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('British Pound Sterling', 'GBP');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Ghana Cedi', 'GHS');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Hong Kong Dollar', 'HKD');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Hungarian Forint', 'HUF');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Indian Rupee', 'INR');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Indonesian Rupiah', 'IDR');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Israeli New Shekel', 'ILS');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Japanese Yen', 'JPY');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Kenyan Shilling', 'KES');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Kuwaiti Dinar', 'KWD');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Kazakhstani Tenge', 'KZT');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Lebanese Pound', 'LBP');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Malaysian Ringgit', 'MYR');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Mexican Peso', 'MXN');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Nigerian Naira', 'NGN');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Norwegian Krone', 'NOK');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('New Zealand Dollar', 'NZD');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Omani Rial', 'OMR');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Pakistani Rupee', 'PKR');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Peruvian Sol', 'PEN');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Philippine Peso', 'PHP');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Qatari Rial', 'QAR');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Romanian Leu', 'RON');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Russian Ruble', 'RUB');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Saudi Riyal', 'SAR');
INSERT INTO JS_Mn_Money (Nombre, Simbolo) VALUES ('Swedish Krona', 'SEK');


INSERT INTO JS_Us_UserAccount (FirstName, LastName, RoutePhoto, [User],[Password], BirthDay,Role)
VALUES (
    'Pepito',
    'Pereza',
    NULL,
    'admin1',
    -- Convertimos nuestra clase en un hash
    CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', '12345'), 2),
    '1990-01-01',
    'Admin'
);

INSERT INTO JS_Us_UserAccount (FirstName, LastName, RoutePhoto,[User],[Password], BirthDay,Role)
VALUES (
    'Stella',
    'Guerrero',
    NULL,
    'user1',
    -- Convertimos nuestra clase en un hash
    CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', '12345'), 2),
    '1990-01-01',
    'User'
);