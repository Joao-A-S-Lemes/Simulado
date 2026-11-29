import axios from "axios";
import { FormEvent, useState } from "react";
import { Consumidor } from "../../models/Consumidor";

function CadastrarConsumidor() {
    const [nome, setNome] = useState("");
    const [cpf, setCpf] = useState("");
    const [cidade, setCidade] = useState("");
    const [mensagem, setMensagem] = useState("");
    const [erro, setErro] = useState("");

    function submeterConsumidor(e: FormEvent<HTMLFormElement>) {
        e.preventDefault();
        enviarConsumidorAPI();
    }

    async function enviarConsumidorAPI() {
        const consumidor: Consumidor = { nome, cpf, cidade };

        try {
            await axios.post("http://localhost:5100/api/consumidor/cadastrar", consumidor);
            setErro("");
            setMensagem("Consumidor cadastrado!");
        } catch (error) {
            setMensagem("");
            if (axios.isAxiosError(error) && error.response) {
                setErro(String(error.response.data));
            } else {
                setErro("Não foi possível conectar à API.");
            }
        }
    }

    return (
        <div>
            <form onSubmit={submeterConsumidor}>
                <h1>Cadastrar Consumidor</h1>
                <div>
                    <label>Nome</label>
                    <input type="text" value={nome} onChange={(e) => setNome(e.target.value)} required />
                </div>
                <div>
                    <label>CPF</label>
                    <input type="text" value={cpf} onChange={(e) => setCpf(e.target.value)} required />
                </div>
                <div>
                    <label>Cidade</label>
                    <input type="text" value={cidade} onChange={(e) => setCidade(e.target.value)} required />
                </div>
                <button type="submit">Cadastrar</button>
            </form>
            {mensagem && <p style={{ color: "green" }}>{mensagem}</p>}
            {erro && <p style={{ color: "red" }}>{erro}</p>}
        </div>
    );
}

export default CadastrarConsumidor;