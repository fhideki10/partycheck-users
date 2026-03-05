-- ============================================================
-- SCRIPT DE CRIAÇÃO DO BANCO DE DADOS
-- Sistema de Confirmação de Eventos
-- ============================================================
-- Ordem de criação baseada em dependências de Foreign Keys
-- ============================================================

-- ============================================================
-- 1. TABELAS BASE (sem dependências)
-- ============================================================

-- Tabela de tipos de tarifa
CREATE TABLE TB_TIPO_TARIFA (
    ID_TIPO_TARIFA INT AUTO_INCREMENT PRIMARY KEY,
    NOME_TIPO_TARIFA VARCHAR(50) NOT NULL,
    DESC_TIPO_TARIFA VARCHAR(255) NOT NULL
);

-- Tabela de tipos de evento
CREATE TABLE TB_TIPO_EVENTO (
    ID_TIPO_EVENTO INT AUTO_INCREMENT PRIMARY KEY,
    DESC_TIPO_EVENTO VARCHAR(100) NOT NULL
);

-- Tabela de perfis de usuário
CREATE TABLE TB_PERFIL_USUARIO (
    ID_PERFIL INT AUTO_INCREMENT PRIMARY KEY,
    NOME_PERFIL VARCHAR(50) NOT NULL,
    DESCRICAO VARCHAR(255) NOT NULL,
    UNIQUE KEY uk_nome_perfil (NOME_PERFIL)
);


-- ============================================================
-- 2. TABELAS DE NÍVEL 1 (dependem apenas de tabelas base)
-- ============================================================

-- Tabela de empresas (depende de TB_TIPO_TARIFA)
CREATE TABLE TB_EMPRESA (
    ID_EMPRESA CHAR(36) PRIMARY KEY,
    NOME_FANTASIA VARCHAR(100) NOT NULL,
    RAZAO_SOCIAL VARCHAR(150) NOT NULL,
    CNPJ CHAR(14) NOT NULL,
    CEP CHAR(8) NOT NULL,
    LOGRADOURO VARCHAR(150) NOT NULL,
    TELEFONE VARCHAR(15),
    EMAIL VARCHAR(100) NOT NULL,
    ID_TIPO_TARIFA INT NOT NULL,
    COR_SITE VARCHAR(7),
    IMG_LOGO VARCHAR(255),
    DTH_INCL DATETIME NOT NULL,
    ID_USUARIO_INCL CHAR(36) NOT NULL,
    STATUS ENUM('ATIVO','INATIVO') DEFAULT 'ATIVO',
    FOREIGN KEY (ID_TIPO_TARIFA) REFERENCES TB_TIPO_TARIFA(ID_TIPO_TARIFA),
    INDEX idx_tarifa (ID_TIPO_TARIFA)
);

-- Tabela de usuários
CREATE TABLE TB_USUARIO (
    ID_USUARIO CHAR(36) PRIMARY KEY,
    COGNITO_SUB VARCHAR(255) NOT NULL UNIQUE,
    NOME VARCHAR(100) NOT NULL,
    CPF CHAR(11) NOT NULL UNIQUE,
    EMAIL VARCHAR(100) NOT NULL UNIQUE,
    TELEFONE VARCHAR(15),
    ID_PERFIL INT NOT NULL,
    ID_EMPRESA CHAR(36) NULL,
    DTH_CADASTRO DATETIME NOT NULL,
    DTH_ULTIMO_ACESSO DATETIME,
    STATUS ENUM('ATIVO','INATIVO','BLOQUEADO') DEFAULT 'ATIVO',
    FOREIGN KEY (ID_PERFIL) REFERENCES TB_PERFIL_USUARIO(ID_PERFIL),
    INDEX idx_cognito_sub (COGNITO_SUB),
    INDEX idx_cpf (CPF),
    INDEX idx_perfil (ID_PERFIL),
    INDEX idx_empresa (ID_EMPRESA)
);



-- ============================================================
-- 3. TABELAS DE NÍVEL 2 (dependem de tabelas de nível 1)
-- ============================================================

-- Tabela de preços por empresa (depende de TB_EMPRESA)
CREATE TABLE TB_PRECO_EVENTO_EMPRESA (
    ID_EMPRESA CHAR(36) PRIMARY KEY,
    PRECO DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (ID_EMPRESA) REFERENCES TB_EMPRESA(ID_EMPRESA) ON DELETE CASCADE
);

-- Tabela de eventos
CREATE TABLE TB_EVENTO (
    ID_EVENTO CHAR(36) PRIMARY KEY,
    ID_EMPRESA CHAR(36) NOT NULL,
    ID_USUARIO_DONO CHAR(36) NOT NULL,
    NOME_EVENTO VARCHAR(100) NOT NULL,
    DTH_INCL DATETIME NOT NULL,
    DTH_ALT DATETIME NOT NULL,
    DTH_EVENTO DATETIME NOT NULL,
    TIPO_EVENTO INT NOT NULL,
    STATUS ENUM('A','E','C') NOT NULL,
    /*
    A - Ativo
    E - Encerrado
    C - Cancelado
    */
    IND_AUTO_CONVIDADO BOOLEAN NOT NULL,
    IMG_CONVITE VARCHAR(255),
    FOREIGN KEY (ID_EMPRESA) REFERENCES TB_EMPRESA(ID_EMPRESA) ON DELETE CASCADE,
    FOREIGN KEY (ID_USUARIO_DONO) REFERENCES TB_USUARIO(ID_USUARIO) ON DELETE RESTRICT,
    FOREIGN KEY (TIPO_EVENTO) REFERENCES TB_TIPO_EVENTO(ID_TIPO_EVENTO),
    INDEX idx_empresa (ID_EMPRESA),
    INDEX idx_usuario_dono (ID_USUARIO_DONO),
    INDEX idx_tipo_evento (TIPO_EVENTO)
);

-- Tabela de famílias (depende de TB_EVENTO)
CREATE TABLE TB_FAMILIA (
    ID_FAMILIA CHAR(36) PRIMARY KEY,
    ID_EVENTO CHAR(36) NOT NULL,
    NOME_FAMILIA VARCHAR(100) NOT NULL,
    FOREIGN KEY (ID_EVENTO) REFERENCES TB_EVENTO(ID_EVENTO) ON DELETE CASCADE,
    INDEX idx_evento (ID_EVENTO)
);

-- Tabela de convidados (depende de TB_FAMILIA)
CREATE TABLE TB_CONVIDADO (
    ID_CONVIDADO CHAR(36) PRIMARY KEY,
    NOME VARCHAR(100) NOT NULL,
    DT_NASC DATE,
    STATUS ENUM('P','C','N','T') NOT NULL,
    /*
    P - Pendente
    C - Confirmado
    N - Não confirmado
    T - Talvez
    */
    ID_FAMILIA CHAR(36),
    FOREIGN KEY (ID_FAMILIA) REFERENCES TB_FAMILIA(ID_FAMILIA) ON DELETE SET NULL
);


-- ============================================================
-- 4. TABELAS DE RELACIONAMENTO (dependem de múltiplas tabelas)
-- ============================================================

-- Relacionamento Evento-Convidado (depende de TB_EVENTO e TB_CONVIDADO)
CREATE TABLE TB_EVENTO_CONVIDADO (
    ID_EVENTO CHAR(36) NOT NULL,
    ID_CONVIDADO CHAR(36) NOT NULL,
    PRIMARY KEY (ID_EVENTO, ID_CONVIDADO),
    FOREIGN KEY (ID_EVENTO) REFERENCES TB_EVENTO(ID_EVENTO) ON DELETE CASCADE,
    FOREIGN KEY (ID_CONVIDADO) REFERENCES TB_CONVIDADO(ID_CONVIDADO) ON DELETE CASCADE
);


-- ============================================================
-- 5. ADICIONAR FOREIGN KEY CIRCULAR
-- ============================================================

-- Adicionar FK de TB_USUARIO para TB_EMPRESA (após TB_EMPRESA existir)
ALTER TABLE TB_USUARIO
ADD CONSTRAINT fk_usuario_empresa
FOREIGN KEY (ID_EMPRESA) REFERENCES TB_EMPRESA(ID_EMPRESA) ON DELETE SET NULL;

ALTER TABLE TB_EMPRESA
ADD CONSTRAINT fk_empresa_usuario_incl
FOREIGN KEY (ID_USUARIO_INCL) REFERENCES TB_USUARIO(ID_USUARIO) ON DELETE RESTRICT;
