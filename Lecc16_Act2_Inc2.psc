Algoritmo Lecc16_Act2_Inc2
	Dimension numerosEnteros[8]
	Definir indice, numerosMayores, posicionMayor Como Entero
	Para indice<-1 Hasta 8  Hacer
		Escribir "ingrese el numero ", indice  ":"
		Leer numerosEnteros[indice]
		Si indice = 1 Entonces
			numerosMayores = numerosEnteros [indice]
			posicionMayor = indice 
		SiNo
			Si numerosEnteros[indice] > numerosMayores Entonces
				numerosMayores = numerosEnteros[indice]
				posicionMayor = indice
			Fin Si
		Fin Si
	Fin Para
	Escribir "el numero mayor es:", numerosMayores
	Escribir "se encuentra en la posicion: ", posicionMayor
FinAlgoritmo
