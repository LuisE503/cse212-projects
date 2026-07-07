using System;
using System.Collections.Generic;

public static class Arrays
{
    /// <summary>
    /// This function will produce an array of size 'length' filled with multiples of 'number'.
    /// For example, MultiplesOf(3, 5) will print: {3, 6, 9, 12, 15}
    /// </summary>
    public static double[] MultiplesOf(double number, int length)
    {
        // === PLAN DE IMPLEMENTACIÓN (Rúbrica: 10 pts) ===
        // 1. Crear e inicializar un nuevo array de tipo 'double' con el tamaño definido por el parámetro 'length'.
        // 2. Crear un bucle (for) que se repita tantas veces como indique 'length', utilizando un índice (i) que comience en 0.
        // 3. En cada iteración, calcular el múltiplo correspondiente multiplicando el 'number' inicial por el número de iteración actual (i + 1).
        //    - Por ejemplo, si i = 0, el primer múltiplo es number * 1. Si i = 1, el segundo es number * 2, y así sucesivamente.
        // 4. Asignar el resultado de esa multiplicación en la posición actual del array (index i).
        // 5. Una vez que el bucle termine, retornar el array completo con todos los múltiplos generados.

        // === CÓDIGO (Rúbrica: 15 pts) ===
        // Paso 1: Inicializar el array del tamaño solicitado
        double[] result = new double[length];

        // Paso 2 y 3: Iterar para calcular cada múltiplo
        for (int i = 0; i < length; i++)
        {
            // Paso 4: Calcular usando (i + 1) para que empiece multiplicando por 1, 2, 3...
            result[i] = number * (i + 1);
        }

        // Paso 5: Retornar el array
        return result;
    }

    /// <summary>
    /// Rotate the list to the right by the specified amount.
    /// For example, if the data is {1, 2, 3, 4, 5, 6, 7, 8, 9} and amount is 3,
    /// the list after the function runs should be {7, 8, 9, 1, 2, 3, 4, 5, 6}.
    /// </summary>
    public static void RotateListRight(List<int> data, int amount)
    {
        // === PLAN DE IMPLEMENTACIÓN (Rúbrica: 10 pts) ===
        // 1. Validar escenarios base: Si la lista está vacía, tiene un solo elemento, o si el 'amount' de rotación 
        //    es igual al tamaño de la lista (lo que significaría que queda igual), terminar la función de inmediato.
        // 2. Determinar el punto de corte exacto para dividir la lista. La cantidad de elementos que se moverán 
        //    desde el final hacia el principio está definida por 'amount'.
        // 3. Obtener la sección del final que se va a mover (los últimos 'amount' elementos) utilizando el método 'GetRange'.
        //    - El índice de inicio será: data.Count - amount.
        //    - La cantidad de elementos a tomar será: amount.
        // 4. Obtener la sección del inicio que se va a desplazar hacia la derecha (el resto de la lista).
        //    - El índice de inicio será 0.
        //    - La cantidad de elementos a tomar será: data.Count - amount.
        // 5. Limpiar por completo la lista original usando 'Clear()' para reestructurarla sin perder la referencia del objeto.
        // 6. Agregar primero la sección que obtuvimos del final utilizando 'AddRange()'.
        // 7. Agregar inmediatamente después la sección que obtuvimos del principio utilizando 'AddRange()'.

        // === CÓDIGO (Rúbrica: 15 pts) ===
        // Paso 1: Casos base
        if (data == null || data.Count <= 1 || amount == data.Count)
        {
            return;
        }

        // Paso 2 y 3: Obtener la parte final que pasará al principio
        List<int> paraElPrincipio = data.GetRange(data.Count - amount, amount);

        // Paso 4: Obtener la parte inicial que se moverá a la derecha
        List<int> paraElFinal = data.GetRange(0, data.Count - amount);

        // Paso 5: Limpiar la lista original
        data.Clear();

        // Paso 6 y 7: Reconstruir la lista en el orden correcto
        data.AddRange(paraElPrincipio);
        data.AddRange(paraElFinal);
    }
}