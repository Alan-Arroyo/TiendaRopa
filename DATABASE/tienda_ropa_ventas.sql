-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Servidor: 127.0.0.1
-- Tiempo de generación: 17-12-2026 a las 04:04:49
-- Versión del servidor: 10.4.32-MariaDB
-- Versión de PHP: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Base de datos: `tienda_ropa_ventas`
--

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `clientes`
--

CREATE TABLE `clientes` (
  `ClienteId` int(11) NOT NULL,
  `NombreCompleto` varchar(120) NOT NULL,
  `Cedula` varchar(20) NOT NULL,
  `Telefono` varchar(20) DEFAULT NULL,
  `Correo` varchar(100) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Volcado de datos para la tabla `clientes`
--

INSERT INTO `clientes` (`ClienteId`, `NombreCompleto`, `Cedula`, `Telefono`, `Correo`) VALUES
(1, 'Alan Arroyo', '0912345678', '0992256670', 'alanal14@uniandes.edu.ec'),
(2, 'María Fernanda Torres', '0803456789', '0991234567', 'maria.torres@gmail.com'),
(3, 'Luis Alberto Vera', '1712345678', '0987654321', 'luis.vera@hotmail.com'),
(4, 'Andrea Carolina Paredes', '0923456781', '0965432109', 'andrea.paredes@outlook.com');

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `detallesventa`
--

CREATE TABLE `detallesventa` (
  `DetalleVentaId` int(11) NOT NULL,
  `VentaId` int(11) NOT NULL,
  `ProductoId` int(11) NOT NULL,
  `Cantidad` int(11) NOT NULL,
  `PrecioUnitario` decimal(10,2) NOT NULL,
  `Subtotal` decimal(10,2) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Volcado de datos para la tabla `detallesventa`
--

INSERT INTO `detallesventa` (`DetalleVentaId`, `VentaId`, `ProductoId`, `Cantidad`, `PrecioUnitario`, `Subtotal`) VALUES
(2, 2, 1, 1, 15.50, 15.50);

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `empleados`
--

CREATE TABLE `empleados` (
  `EmpleadoId` int(11) NOT NULL,
  `NombreCompleto` varchar(120) NOT NULL,
  `Cargo` varchar(60) NOT NULL,
  `Usuario` varchar(50) NOT NULL,
  `Clave` varchar(100) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Volcado de datos para la tabla `empleados`
--

INSERT INTO `empleados` (`EmpleadoId`, `NombreCompleto`, `Cargo`, `Usuario`, `Clave`) VALUES
(1, 'Carlos Mendoza', 'Vendedor', 'cmendoza', '123456'),
(2, 'Valeria Sofía Gómez', 'Cajera', 'vgomez', 'valeria123'),
(3, 'Diego Alejandro Ortiz', 'Vendedor', 'dortiz', 'diego456'),
(4, 'Sofía Marcela Castro', 'Administradora', 'scastro', 'sofia789');

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `productos`
--

CREATE TABLE `productos` (
  `ProductoId` int(11) NOT NULL,
  `Nombre` varchar(100) NOT NULL,
  `Talla` varchar(10) NOT NULL,
  `Color` varchar(30) NOT NULL,
  `Precio` decimal(10,2) NOT NULL,
  `Stock` int(11) NOT NULL DEFAULT 0
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Volcado de datos para la tabla `productos`
--

INSERT INTO `productos` (`ProductoId`, `Nombre`, `Talla`, `Color`, `Precio`, `Stock`) VALUES
(1, 'Camiseta básica', 'M', 'Negro', 15.50, 17),
(3, 'Jeans slim fit', '32', 'Azul oscuro', 28.50, 15),
(4, 'Polo oversize', 'XL', 'Blanco', 14.25, 25);

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `ventas`
--

CREATE TABLE `ventas` (
  `VentaId` int(11) NOT NULL,
  `Fecha` datetime NOT NULL DEFAULT current_timestamp(),
  `ClienteId` int(11) NOT NULL,
  `EmpleadoId` int(11) NOT NULL,
  `Total` decimal(10,2) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Volcado de datos para la tabla `ventas`
--

INSERT INTO `ventas` (`VentaId`, `Fecha`, `ClienteId`, `EmpleadoId`, `Total`) VALUES
(2, '2026-12-16 21:53:48', 1, 1, 15.50);

--
-- Índices para tablas volcadas
--

--
-- Indices de la tabla `clientes`
--
ALTER TABLE `clientes`
  ADD PRIMARY KEY (`ClienteId`),
  ADD UNIQUE KEY `Cedula` (`Cedula`);

--
-- Indices de la tabla `detallesventa`
--
ALTER TABLE `detallesventa`
  ADD PRIMARY KEY (`DetalleVentaId`),
  ADD KEY `FK_Detalles_Ventas` (`VentaId`),
  ADD KEY `FK_Detalles_Productos` (`ProductoId`);

--
-- Indices de la tabla `empleados`
--
ALTER TABLE `empleados`
  ADD PRIMARY KEY (`EmpleadoId`),
  ADD UNIQUE KEY `Usuario` (`Usuario`);

--
-- Indices de la tabla `productos`
--
ALTER TABLE `productos`
  ADD PRIMARY KEY (`ProductoId`);

--
-- Indices de la tabla `ventas`
--
ALTER TABLE `ventas`
  ADD PRIMARY KEY (`VentaId`),
  ADD KEY `FK_Ventas_Clientes` (`ClienteId`),
  ADD KEY `FK_Ventas_Empleados` (`EmpleadoId`);

--
-- AUTO_INCREMENT de las tablas volcadas
--

--
-- AUTO_INCREMENT de la tabla `clientes`
--
ALTER TABLE `clientes`
  MODIFY `ClienteId` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT de la tabla `detallesventa`
--
ALTER TABLE `detallesventa`
  MODIFY `DetalleVentaId` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=3;

--
-- AUTO_INCREMENT de la tabla `empleados`
--
ALTER TABLE `empleados`
  MODIFY `EmpleadoId` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT de la tabla `productos`
--
ALTER TABLE `productos`
  MODIFY `ProductoId` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT de la tabla `ventas`
--
ALTER TABLE `ventas`
  MODIFY `VentaId` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=3;

--
-- Restricciones para tablas volcadas
--

--
-- Filtros para la tabla `detallesventa`
--
ALTER TABLE `detallesventa`
  ADD CONSTRAINT `FK_Detalles_Productos` FOREIGN KEY (`ProductoId`) REFERENCES `productos` (`ProductoId`),
  ADD CONSTRAINT `FK_Detalles_Ventas` FOREIGN KEY (`VentaId`) REFERENCES `ventas` (`VentaId`) ON DELETE CASCADE;

--
-- Filtros para la tabla `ventas`
--
ALTER TABLE `ventas`
  ADD CONSTRAINT `FK_Ventas_Clientes` FOREIGN KEY (`ClienteId`) REFERENCES `clientes` (`ClienteId`),
  ADD CONSTRAINT `FK_Ventas_Empleados` FOREIGN KEY (`EmpleadoId`) REFERENCES `empleados` (`EmpleadoId`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
