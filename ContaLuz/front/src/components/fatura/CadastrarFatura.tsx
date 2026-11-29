import axios from "axios";
import { FormEvent, useEffect, useState } from "react";
import { Consumidor } from "../../models/Consumidor";
import { Fatura } from "../../models/Fatura";

function CadastrarFatura() {
    const [consumidores, setConsumidores] = useState<Consumidor[]>([]);
    const [consumidorId, setConsumidorId] = useState("");
    const [mes, setMes] = useState("");
    const [ano, setAno] = useState("");
    const [consumo, setConsumo] = useState("");
    const [bandeira, setBandeira] = useState("verde");
    const [mensagem, setMensagem] = useState("");
    const [erro, setErro] = useState("");

    useEffect(() => {
        listarConsumidoresAPI();
    }, []);

    async function listarConsumidoresAPI() {
        try {
            const resposta = await axios.get<Consumidor[]>("http://localhost:5100/api/consumidor/listar");
            setConsumidores(resposta.data);
        } catch (error) {
            setConsumidores([]);
            setErro("Cadastre um consumidor antes de gerar uma fatura.");
        }
    }

    function submeterFatura(e: FormEvent<HTMLFormElement>) {
        e.preventDefault();
        enviarFaturaAPI();
    }

    async function enviarFaturaAPI() {
        const fatura: Fatura = {
            consumidorId: Number(consumidorId),
            mes: Number(mes),
            ano: Number(ano),
            consumoKwh: Number(consumo),
            bandeira,
        };

        try {
            const resposta = await axios.post<Fatura>("http://localhost:5100/api/fatura/cadastrar", fatura);
            setErro("");
            setMensagem(
                "Fatura cadastrada! Total a pagar: " +
                (resposta.data.totalPagar ?? 0).toLocaleString("pt-BR", { style: "currency", currency: "BRL" })
            );
        } catch (error) {
            setMensagem("");
            if (axios.isAxiosError(error) && error.response) {
                setErro(String(error.response.data));      // mensagem do BadRequest / NotFound da API
            } else {
                setErro("Não foi possível conectar à API.");
            }
        }
    }

    return (
        <div>
            <form onSubmit={submeterFatura}>
                <h1>Cadastrar Fatura</h1>

                <div>
                    <label>Consumidor</label>
                    <select value={consumidorId} onChange={(e) => setConsumidorId(e.target.value)} required>
                        <option value="">Selecione...</option>
                        {consumidores.map((consumidor) => (
                            <option key={consumidor.id} value={consumidor.id}>
                                {consumidor.nome} - {consumidor.cpf}
                            </option>
                        ))}
                    </select>
                </div>
                <div>
                    <label>Mês</label>
                    <input type="number" value={mes} onChange={(e) => setMes(e.target.value)} required />
                </div>
                <div>
                    <label>Ano</label>
                    <input type="number" value={ano} onChange={(e) => setAno(e.target.value)} required />
                </div>
                <div>
                    <label>Consumo (kWh)</label>
                    <input type="number" step="0.01" value={consumo} onChange={(e) => setConsumo(e.target.value)} required />
                </div>
                <div>
                    <label>Bandeira</label>
                    <select value={bandeira} onChange={(e) => setBandeira(e.target.value)}>
                        <option value="verde">Verde</option>
                        <option value="amarela">Amarela</option>
                        <option value="vermelha">Vermelha</option>
                    </select>
                </div>
                <button type="submit">Cadastrar</button>
            </form>

            {mensagem && <p style={{ color: "green" }}>{mensagem}</p>}
            {erro && <p style={{ color: "red" }}>{erro}</p>}
        </div>
    );
}

export default CadastrarFatura;