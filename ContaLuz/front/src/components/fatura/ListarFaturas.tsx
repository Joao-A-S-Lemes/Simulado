import axios from "axios";
import { useEffect, useState } from "react";
import { Fatura } from "../../models/Fatura";

function formatarMoeda(valor?: number): string {
    return (valor ?? 0).toLocaleString("pt-BR", { style: "currency", currency: "BRL" });
}

function ListarFaturas() {
    const [faturas, setFaturas] = useState<Fatura[]>([]);
    const [total, setTotal] = useState(0);
    const [mensagem, setMensagem] = useState("");

    useEffect(() => {
        carregarDados();
    }, []);

    async function carregarDados() {
        await listarFaturasAPI();
        await buscarTotalAPI();
    }

    async function listarFaturasAPI() {
        try {
            const resposta = await axios.get<Fatura[]>("http://localhost:5100/api/fatura/listar");
            setFaturas(resposta.data);
            setMensagem("");
        } catch (error) {
            setFaturas([]);                              // 404: sem faturas
            setMensagem("Nenhuma fatura cadastrada.");
        }
    }

    async function buscarTotalAPI() {
        try {
            const resposta = await axios.get<{ totalArrecadado: number }>(
                "http://localhost:5100/api/fatura/total-arrecadado"
            );
            setTotal(resposta.data.totalArrecadado);
        } catch (error) {
            setTotal(0);                                 // 404: sem faturas
        }
    }

    async function removerFaturaAPI(cpf: string, mes: number, ano: number) {
        try {
            await axios.delete(`http://localhost:5100/api/fatura/remover/${cpf}/${mes}/${ano}`);
            carregarDados();                             // recarrega lista e total
        } catch (error) {
            console.log(error);
        }
    }

    return (
        <div>
            <h1>Lista de Faturas</h1>
            <h3>Total arrecadado: {formatarMoeda(total)}</h3>

            {mensagem && <p>{mensagem}</p>}

            <table>
                <thead>
                    <tr>
                        <th>#</th>
                        <th>Consumidor</th>
                        <th>CPF</th>
                        <th>Mês/Ano</th>
                        <th>Consumo (kWh)</th>
                        <th>Bandeira</th>
                        <th>Total a pagar</th>
                        <th>Remover</th>
                    </tr>
                </thead>
                <tbody>
                    {faturas.map((fatura) => (
                        <tr key={fatura.id}>
                            <td>{fatura.id}</td>
                            <td>{fatura.consumidor?.nome}</td>
                            <td>{fatura.consumidor?.cpf}</td>
                            <td>{fatura.mes}/{fatura.ano}</td>
                            <td>{fatura.consumoKwh}</td>
                            <td>{fatura.bandeira}</td>
                            <td>{formatarMoeda(fatura.totalPagar)}</td>
                            <td>
                                <button
                                    onClick={() =>
                                        removerFaturaAPI(fatura.consumidor?.cpf ?? "", fatura.mes, fatura.ano)
                                    }
                                >
                                    Remover
                                </button>
                            </td>
                        </tr>
                    ))}
                </tbody>
            </table>
        </div>
    );
}

export default ListarFaturas;