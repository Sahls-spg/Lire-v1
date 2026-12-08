import style from './Login.module.css'
import { useState } from "react";
import Logo from "../../assets/img/Logo.png"
import LoginAPI from "../../services/loginAPI";
import { FormControl, FormGroup, FormLabel, Form } from "react-bootstrap";
import { IoIosEye, IoIosEyeOff } from "react-icons/io";
import { useNavigate } from "react-router-dom"
import { Link } from "react-router-dom";
import { useAlert } from '../../componentes/Alert/AlertContext';

export function Login() {
    const [email, setEmail] = useState('');
    const [senha, setSenha] = useState('');
    const [verSenha, setVerSenha] = useState('password');

    const navigate = useNavigate();
    const { mostrarAlerta } = useAlert();

    async function handleSenha() {
        verSenha === 'password' ? setVerSenha('text') : setVerSenha('password')
    }

    async function handleLogin(e) {
        e.preventDefault();

        try {
            const { data } = await LoginAPI.loginAsync(email.trim(), senha);
            const token = data?.token;

            if (typeof token !== 'string' || !token.trim()) {
                mostrarAlerta("O servidor não retornou uma sessão válida.", 'danger');
                return;
            }

            localStorage.setItem("token", token);
            navigate("/recomendacoes", { replace: true });
            mostrarAlerta("Bem-vindo(a) ao Lire!", 'success');
        }
        catch (error) {
            if (error.response?.status === 400) 
            {
                mostrarAlerta("Confira os dados informados e tente novamente.", 'danger');
            }
            else if (error.response?.status === 401) 
            {
                mostrarAlerta("E-mail ou senha inválidos.", 'danger');
                setSenha("");
            }
            else 
            {
                mostrarAlerta("Erro ao fazer login.", 'danger');
            }
        }
    }

    return (
        <div className={style.pagina_login}>
            <div className={style.login_conteudo}>
                <img src={Logo} alt="Logo-Lire" className={style.logo} />

                <Form onSubmit={handleLogin}>
                    <FormGroup controlId="formEmail" className="mb-3">
                        <Form.Label>E-mail</Form.Label>
                        <FormControl
                            type="email"
                            placeholder="Digite seu e-mail"
                            name="email"
                            value={email}
                            onChange={(e) => setEmail(e.target.value)}
                            required
                        />
                    </FormGroup>
                    <FormGroup controlId="formSenha" className="mb-3">
                        <FormLabel>Senha</FormLabel>
                        <div className={style.campo_senha}>
                            <FormControl
                                type={verSenha}
                                placeholder="Digite sua senha"
                                name="senha"
                                value={senha}
                                onChange={(e) => setSenha(e.target.value)}
                                required
                            />
                            <button type={"button"} onClick={handleSenha} className={style.botao_verSenha} aria-label={verSenha === "password" ? "Mostrar senha" : "Ocultar senha"}>
                                {verSenha === 'password' ? <IoIosEyeOff /> : <IoIosEye />}
                            </button>
                        </div>
                    </FormGroup>
                    <button type="submit" className={style.botao_entrar}>Entrar</button>
                </Form>
                <p>Ainda não tem conta? {" "}
                    <Link to="/cadastro" className={style.link_cadastro}>Cadastre-se</Link>
                </p>
            </div>
        </div>
    )
}