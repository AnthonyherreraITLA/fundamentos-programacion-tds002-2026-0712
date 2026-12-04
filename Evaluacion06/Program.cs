using System;

namespace Evaluacion06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Balance inicial de la cuenta en Pesos Dominicanos (RD$)
            double saldoCuenta = 15000.00;
            int opcion;

            // =========================================================================
            // PARTE 1: ANTHONY GABRIEL PEÑA HERRERA (2026-0712)
            // Menú principal (do-while + switch), validaciones y Opción 1
            // =========================================================================
            do
            {
                MostrarMenuPrincipal();
                if (!int.TryParse(Console.ReadLine() ?? "", out opcion))
                {
                    opcion = -1;
                }

                Console.WriteLine();

                switch (opcion)
                {
                    case 1:
                        ConsultarBalance(saldoCuenta);
                        break;

                    case 2:
                        Console.WriteLine("--- DEPÓSITO / RECEPCIÓN DE REMESA ---");
                        Console.WriteLine("1. Depósito en Pesos Dominicanos (RD$)");
                        Console.WriteLine("2. Recibir Remesa en Dólares (USD -> RD$)");
                        int tipoMoneda = LeerEnteroPositivo("Seleccione moneda (1 o 2): ");

                        if (tipoMoneda == 1 || tipoMoneda == 2)
                        {
                            double montoDeposito = LeerMontoPositivo("Ingrese el monto a depositar: ");
                            bool esDolar = (tipoMoneda == 2);
                            saldoCuenta = CalcularNuevoSaldoDeposito(saldoCuenta, montoDeposito, esDolar);
                            Console.WriteLine($"Nuevo balance disponible: RD$ {saldoCuenta:N2}");
                        }
                        else
                        {
                            Console.WriteLine("Tipo de moneda no válido. Operación cancelada.");
                        }
                        break;

                    case 3:
                        Console.WriteLine("--- RETIRO / CONTROL DE GASTOS ---");
                        double montoRetiro = LeerMontoPositivo("Ingrese el monto a retirar (RD$): ");
                        saldoCuenta = CalcularNuevoSaldoRetiro(saldoCuenta, montoRetiro);
                        break;

                    case 4:
                        Console.WriteLine("--- SIMULADOR DE CUOTAS DE PRÉSTAMO ---");
                        double montoPrestamo = LeerMontoPositivo("Monto del préstamo solicitado (RD$): ");
                        int meses = LeerEnteroPositivo("Plazo en meses (ej. 6, 12, 24): ");
                        SimularCuotasPrestamo(montoPrestamo, meses);
                        break;

                    case 0:
                        Console.WriteLine("Gracias por usar Banco Digital RD. ¡Feliz resto del día!");
                        break;

                    default:
                        Console.WriteLine("Opción inválida. Elija un número entre 0 y 4.");
                        break;
                }

                if (opcion != 0)
                {
                    Console.WriteLine("\nPresione cualquier tecla para volver al menú...");
                    Console.ReadKey();
                    Console.Clear();
                }

            } while (opcion != 0);
        }

        static void MostrarMenuPrincipal()
        {
            Console.WriteLine("======================================================");
            Console.WriteLine("      BANCO DIGITAL RD - GESTIÓN FINANCIERA (C#)      ");
            Console.WriteLine("======================================================");
            Console.WriteLine("1. Consultar balance y estado de cuenta");
            Console.WriteLine("2. Depositar dinero o convertir remesa (USD -> RD$)");
            Console.WriteLine("3. Retirar dinero (con alerta de presupuesto bajo)");
            Console.WriteLine("4. Simulador de cuotas de préstamo bancario");
            Console.WriteLine("0. Salir");
            Console.WriteLine("======================================================");
            Console.Write("Seleccione una opción: ");
        }

        // Método de Opción 1 (Anthony Gabriel Peña Herrera - 2026-0712)
        static void ConsultarBalance(double saldo)
        {
            Console.WriteLine("--- ESTADO DE CUENTA ---");
            Console.WriteLine($"Balance actual: RD$ {saldo:N2}");

            if (saldo >= 10000)
                Console.WriteLine("Estado financiero: Saludable (Fondo de emergencia cubierto).");
            else if (saldo >= 2000)
                Console.WriteLine("Estado financiero: Estable (Controle sus gastos hormiga).");
            else
                Console.WriteLine("Estado financiero: Crítico (Balance por debajo de RD$ 2,000.00).");
        }

        // =========================================================================
        // PARTE 2: DAYAN YENEVE REYES SANCHEZ (2026-1515)
        // Método con parámetros y return para depósitos y remesas USD -> RD$
        // =========================================================================
        static double CalcularNuevoSaldoDeposito(double saldoActual, double monto, bool esDolar)
        {
            const double TASA_DOLAR = 60.50;
            double montoEnPesos = monto;

            if (esDolar)
            {
                montoEnPesos = monto * TASA_DOLAR;
                Console.WriteLine($"Conversión aplicada (Tasa RD$ {TASA_DOLAR:N2}): US$ {monto:N2} = RD$ {montoEnPesos:N2}");
            }

            Console.WriteLine($"Depósito acreditado por: RD$ {montoEnPesos:N2}");
            return saldoActual + montoEnPesos;
        }

        // =========================================================================
        // PARTE 3: RICHARD EDUARDO DAMASO BATISTA (2026-1539)
        // Método con decisiones if y return para retiros y alertas
        // =========================================================================
        static double CalcularNuevoSaldoRetiro(double saldoActual, double montoRetiro)
        {
            if (montoRetiro > saldoActual)
            {
                Console.WriteLine($"Fondos insuficientes. Su balance actual es RD$ {saldoActual:N2}.");
                return saldoActual;
            }

            double nuevoSaldo = saldoActual - montoRetiro;
            Console.WriteLine($"Retiro exitoso por: RD$ {montoRetiro:N2}");
            Console.WriteLine($"Balance restante:   RD$ {nuevoSaldo:N2}");

            if (nuevoSaldo < 2000)
            {
                Console.WriteLine("ALERTA DE PRESUPUESTO: Su cuenta quedó con menos de RD$ 2,000.00.");
            }

            return nuevoSaldo;
        }

        // =========================================================================
        // PARTE 4: ALBERT ADRIAN PEÑA PONCEANO (2026-0769)
        // Método con ciclo for y formato tabular para cuotas de préstamo
        // Método de simulador de cuitas de prestamo bancario...
        // =========================================================================
        static void SimularCuotasPrestamo(double montoPrestamo, int meses)
        {
            const double TASA_MENSUAL = 0.015; // 1.5% mensual (18% anual)
            double interesTotal = montoPrestamo * TASA_MENSUAL * meses;
            double totalPagar = montoPrestamo + interesTotal;
            double cuotaMensual = totalPagar / meses;

            Console.WriteLine($"\nMonto solicitado: RD$ {montoPrestamo:N2} | Tasa: 1.5% mensual");
            Console.WriteLine($"Total intereses:  RD$ {interesTotal:N2} | Total a pagar: RD$ {totalPagar:N2}\n");
            Console.WriteLine("Mes | Cuota Mensual   | Saldo Pendiente");
            Console.WriteLine("-----------------------------------------");

            double saldoPendiente = totalPagar;

            for (int mes = 1; mes <= meses; mes++)
            {
                saldoPendiente -= cuotaMensual;
                if (saldoPendiente < 0) saldoPendiente = 0;

                Console.WriteLine($"{mes,3} | RD$ {cuotaMensual,11:N2} | RD$ {saldoPendiente,11:N2}");
            }
        }

        // =========================================================================
        // MÉTODOS DE VALIDACIÓN DE ENTRADAS (TryParse)
        // =========================================================================
        static double LeerMontoPositivo(string mensaje)
        {
            double valor;
            while (true)
            {
                Console.Write(mensaje);
                if (double.TryParse(Console.ReadLine() ?? "", out valor) && valor > 0)
                {
                    return valor;
                }
                Console.WriteLine("Entrada no válida. Ingrese un monto numérico mayor a 0.");
            }
        }

        static int LeerEnteroPositivo(string mensaje)
        {
            int valor;
            while (true)
            {
                Console.Write(mensaje);
                if (int.TryParse(Console.ReadLine() ?? "", out valor) && valor > 0)
                {
                    return valor;
                }
                Console.WriteLine("Entrada no válida. Ingrese un número entero mayor a 0.");
            }
        }
    }
}
