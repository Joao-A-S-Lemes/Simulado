import { Consumidor } from "./Consumidor";

export interface Fatura {
    id?: number;
    consumidorId: number;
    consumidor?: Consumidor;
    mes: number;
    ano: number;
    consumoKwh: number;
    bandeira: string;
    valorEnergia?: number;
    adicionalBandeira?: number;
    iluminacaoPublica?: number;
    icms?: number;
    totalPagar?: number;
    criadoEm?: string;
}