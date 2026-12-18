
-- Script de criação do banco: gerenciamento_veiculos

-- 1. Tabela de Marcas
CREATE TABLE marca (
    codigo SERIAL PRIMARY KEY,
    nome VARCHAR(100) NOT NULL,
    CONSTRAINT uq_marca_nome UNIQUE (nome),
    CONSTRAINT ck_marca_nome_nao_vazio CHECK (LENGTH(TRIM(nome)) > 0)
);

-- 2. Tabela de Veículos (suporta herança Carro / Moto)
CREATE TABLE veiculo (
    codigo SERIAL PRIMARY KEY,
    placa VARCHAR(10) NOT NULL,
    modelo VARCHAR(100) NOT NULL,
    ano INTEGER NOT NULL,
    marca_codigo INTEGER NOT NULL,
    tipo_veiculo VARCHAR(20) NOT NULL,
    quantidade_portas INTEGER NULL,
    cilindradas INTEGER NULL,

    CONSTRAINT uq_veiculo_placa UNIQUE (placa),
    CONSTRAINT ck_veiculo_placa_nao_vazia CHECK (LENGTH(TRIM(placa)) > 0),
    CONSTRAINT ck_veiculo_modelo_nao_vazio CHECK (LENGTH(TRIM(modelo)) > 0),
    CONSTRAINT ck_veiculo_ano CHECK (ano >= 1950 AND ano <= EXTRACT(YEAR FROM CURRENT_DATE)),
    CONSTRAINT ck_veiculo_tipo CHECK (tipo_veiculo IN ('Carro', 'Moto')),
    CONSTRAINT fk_veiculo_marca FOREIGN KEY (marca_codigo)
        REFERENCES marca(codigo)
        ON DELETE RESTRICT
);

-- 3. Tabela de Log de Transações
CREATE TABLE logtransacao (
    id SERIAL PRIMARY KEY,
    tipo_operacao VARCHAR(10) NOT NULL,
    data_hora TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- 4. Função e Trigger para registrar INSERT, UPDATE e DELETE na tabela veiculo
CREATE OR REPLACE FUNCTION registrar_log_veiculo()
RETURNS TRIGGER AS $$
BEGIN
    INSERT INTO logtransacao (tipo_operacao, data_hora)
    VALUES (TG_OP, CURRENT_TIMESTAMP);

    IF TG_OP = 'DELETE' THEN
        RETURN OLD;
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_veiculo_log
AFTER INSERT OR UPDATE OR DELETE ON veiculo
FOR EACH ROW
EXECUTE FUNCTION registrar_log_veiculo();


SELECT * FROM marca;
SELECT * FROM veiculo;
