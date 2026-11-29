import axios from "axios";
import { FormEvent, useEffect, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";
import { Consumidor } from "../../models/Consumidor";

function AlterarConsumidor() {
    const [nome, setNome] = useState("");
    const [cidade, setCidade] = useState("");
    const [erro, setErro] = useState("");
    const { cpf } = useParams();            // pega :cpf da URL
    const navigate = useNavigate();

    useEffect(() => {
        buscarConsumidorAPI();
    }, []);

    async function buscarConsumidorAPI() {
        try {
            const resposta = await axios.get<Consumidor>(`http://localhost:5100/api/consumidor/buscar/${cpf}`);
            setNome(resposta.data.nome);        // preenche o formulário
            setCidade(resposta.data.cidade);
        } catch (error) {
            setErro("Consumidor não encontrado.");
        }
    }

    function submeterConsumidor(e: FormEvent<HTMLFormElement>) {
        e.preventDefault();
        enviarConsumidorAPI();
    }

    async function enviarConsumidorAPI() {
        const consumidor: Consumidor = { nome, cpf: cpf ?? "", cidade };

        try {
            await axios.put(`http://localhost:5100/api/consumidor/alterar/${cpf}`, consumidor);
            navigate("/consumidores");          // volta para a lista
        } catch (error) {
            if (axios.isAxiosError(error) && error.response) {
                setErro(String(error.response.data));
            }
        }
    }

    return (
        <div>
            <form onSubmit={submeterConsumidor}>
                <h1>Alterar Consumidor</h1>
                <p>CPF: {cpf}</p>
                <div>
                    <label>Nome</label>
                    <input type="text" value={nome} onChange={(e) => setNome(e.target.value)} required />
                </div>
                <div>
                    <label>Cidade</label>
                    <input type="text" value={cidade} onChange={(e) => setCidade(e.target.value)} required />
                </div>
                <button type="submit">Salvar</button>
            </form>
            {erro && <p style={{ color: "red" }}>{erro}</p>}
        </div>
    );
}

export default AlterarConsumidor;