import axios from "axios";
import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { Consumidor } from "../../models/Consumidor";

function ListarConsumidores() {
    const [consumidores, setConsumidores] = useState<Consumidor[]>([]);
    const [erro, setErro] = useState("");

    useEffect(() => {
        listarConsumidoresAPI();
    }, []);

    async function listarConsumidoresAPI() {
        try {
            const resposta = await axios.get<Consumidor[]>("http://localhost:5100/api/consumidor/listar");
            setConsumidores(resposta.data);
        } catch (error) {
            setConsumidores([]);        // 404: nenhum consumidor
        }
    }

    async function removerConsumidorAPI(cpf: string) {
        try {
            await axios.delete(`http://localhost:5100/api/consumidor/remover/${cpf}`);
            setErro("");
            listarConsumidoresAPI();
        } catch (error) {
            if (axios.isAxiosError(error) && error.response) {
                setErro(String(error.response.data));   // ex.: consumidor com faturas (400)
            }
        }
    }

    return (
        <div>
            <h1>Lista de Consumidores</h1>
            {erro && <p style={{ color: "red" }}>{erro}</p>}
            <table>
                <thead>
                    <tr>
                        <th>#</th>
                        <th>Nome</th>
                        <th>CPF</th>
                        <th>Cidade</th>
                        <th>Remover</th>
                        <th>Alterar</th>
                    </tr>
                </thead>
                <tbody>
                    {consumidores.map((consumidor) => (
                        <tr key={consumidor.id}>
                            <td>{consumidor.id}</td>
                            <td>{consumidor.nome}</td>
                            <td>{consumidor.cpf}</td>
                            <td>{consumidor.cidade}</td>
                            <td>
                                <button onClick={() => removerConsumidorAPI(consumidor.cpf)}>Remover</button>
                            </td>
                            <td>
                                <Link to={`/consumidor/alterar/${consumidor.cpf}`}>Alterar</Link>
                            </td>
                        </tr>
                    ))}
                </tbody>
            </table>
        </div>
    );
}

export default ListarConsumidores;