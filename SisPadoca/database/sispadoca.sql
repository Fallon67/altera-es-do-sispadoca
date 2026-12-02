CREATE TABLE IF NOT EXISTS estados (
    id INTEGER PRIMARY KEY,
    sigla TEXT NOT NULL UNIQUE,
    nome TEXT NOT NULL
);
CREATE TABLE IF NOT EXISTS municipios (
    id INTEGER PRIMARY KEY,
    estado_id INTEGER NOT NULL,
    nome TEXT NOT NULL,
    ibge_id INTEGER,
    UNIQUE(estado_id, nome),
    FOREIGN KEY(estado_id) REFERENCES estados(id)
);
CREATE TABLE IF NOT EXISTS clientes (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    cpf TEXT NOT NULL UNIQUE,
    nome TEXT NOT NULL,
    sexo TEXT NOT NULL DEFAULT '',
    data_nasc TEXT,
    celular TEXT NOT NULL DEFAULT '',
    email TEXT NOT NULL DEFAULT '',
    cep TEXT NOT NULL DEFAULT '',
    municipio_id INTEGER,
    endereco TEXT NOT NULL DEFAULT '',
    numero TEXT NOT NULL DEFAULT '',
    bairro TEXT NOT NULL DEFAULT '',
    FOREIGN KEY(municipio_id) REFERENCES municipios(id)
);
CREATE TABLE IF NOT EXISTS produtos (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    codigo TEXT NOT NULL UNIQUE,
    descricao TEXT NOT NULL,
    categoria TEXT NOT NULL DEFAULT 'Alimentos',
    unidade TEXT NOT NULL DEFAULT 'un',
    lote TEXT NOT NULL DEFAULT '',
    validade TEXT,
    quantidade REAL NOT NULL DEFAULT 0 CHECK(quantidade >= 0),
    estoque_minimo REAL NOT NULL DEFAULT 0 CHECK(estoque_minimo >= 0)
);
CREATE TABLE IF NOT EXISTS distribuicoes (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    cliente_id INTEGER NOT NULL,
    produto_id INTEGER NOT NULL,
    quantidade REAL NOT NULL CHECK(quantidade > 0),
    data_hora TEXT NOT NULL,
    responsavel TEXT NOT NULL DEFAULT '',
    observacao TEXT NOT NULL DEFAULT '',
    FOREIGN KEY(cliente_id) REFERENCES clientes(id),
    FOREIGN KEY(produto_id) REFERENCES produtos(id)
);
