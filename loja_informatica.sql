-- ============================================================
--  SISTEMA DE GESTÃO DE LOJA DE INFORMÁTICA
--  Banco de Dados: MySQL
--  Projecto 16 - Licenciatura em Engenharia Informática
--  Universidade Kimpa Vita - Uíge, Angola
-- ============================================================

DROP DATABASE IF EXISTS loja_informatica;
CREATE DATABASE loja_informatica
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE loja_informatica;

-- ============================================================
-- TABELA: categoria
-- ============================================================
CREATE TABLE categoria (
    id_categoria   INT          NOT NULL AUTO_INCREMENT,
    nome           VARCHAR(100) NOT NULL,
    descricao      VARCHAR(255),
    PRIMARY KEY (id_categoria)
) ENGINE=InnoDB;

-- ============================================================
-- TABELA: fornecedor
-- ============================================================
CREATE TABLE fornecedor (
    id_fornecedor  INT          NOT NULL AUTO_INCREMENT,
    nome           VARCHAR(150) NOT NULL,
    contacto       VARCHAR(50),
    email          VARCHAR(150),
    endereco       VARCHAR(255),
    PRIMARY KEY (id_fornecedor)
) ENGINE=InnoDB;

-- ============================================================
-- TABELA: cliente
-- ============================================================
CREATE TABLE cliente (
    id_cliente     INT          NOT NULL AUTO_INCREMENT,
    nome           VARCHAR(150) NOT NULL,
    contacto       VARCHAR(50),
    email          VARCHAR(150),
    nif            VARCHAR(20)  UNIQUE,
    PRIMARY KEY (id_cliente)
) ENGINE=InnoDB;

-- ============================================================
-- TABELA: gestor_loja
-- ============================================================
CREATE TABLE gestor_loja (
    id_gestor      INT          NOT NULL AUTO_INCREMENT,
    nome           VARCHAR(150) NOT NULL,
    utilizador     VARCHAR(80)  NOT NULL UNIQUE,
    senha          VARCHAR(255) NOT NULL,  -- armazenar hash (ex: SHA2)
    PRIMARY KEY (id_gestor)
) ENGINE=InnoDB;

-- ============================================================
-- TABELA: produto
-- Enumeração TipoProduto implementada com ENUM do MySQL
-- ============================================================
CREATE TABLE produto (
    id_produto         INT            NOT NULL AUTO_INCREMENT,
    codigo             VARCHAR(50)    NOT NULL UNIQUE,
    nome               VARCHAR(150)   NOT NULL,
    descricao          VARCHAR(500),
    preco              DECIMAL(10,2)  NOT NULL DEFAULT 0.00,
    quantidade_stock   INT            NOT NULL DEFAULT 0,
    nivel_minimo_stock INT            NOT NULL DEFAULT 5,
    tipo               ENUM(
                           'COMPUTADOR',
                           'PERIFERICO',
                           'COMPONENTE',
                           'SOFTWARE'
                       )              NOT NULL,
    id_categoria       INT            NOT NULL,
    id_fornecedor      INT            NOT NULL,
    PRIMARY KEY (id_produto),
    CONSTRAINT fk_produto_categoria
        FOREIGN KEY (id_categoria)
        REFERENCES categoria(id_categoria)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT fk_produto_fornecedor
        FOREIGN KEY (id_fornecedor)
        REFERENCES fornecedor(id_fornecedor)
        ON UPDATE CASCADE ON DELETE RESTRICT
) ENGINE=InnoDB;

-- ============================================================
-- TABELA: venda
-- ============================================================
CREATE TABLE venda (
    id_venda       INT            NOT NULL AUTO_INCREMENT,
    id_cliente     INT            NOT NULL,
    id_gestor      INT            NOT NULL,
    data_venda     DATETIME       NOT NULL DEFAULT CURRENT_TIMESTAMP,
    total_venda    DECIMAL(10,2)  NOT NULL DEFAULT 0.00,
    PRIMARY KEY (id_venda),
    CONSTRAINT fk_venda_cliente
        FOREIGN KEY (id_cliente)
        REFERENCES cliente(id_cliente)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT fk_venda_gestor
        FOREIGN KEY (id_gestor)
        REFERENCES gestor_loja(id_gestor)
        ON UPDATE CASCADE ON DELETE RESTRICT
) ENGINE=InnoDB;

-- ============================================================
-- TABELA: item_venda  (Composição de Venda)
-- ============================================================
CREATE TABLE item_venda (
    id_item          INT            NOT NULL AUTO_INCREMENT,
    id_venda         INT            NOT NULL,
    id_produto       INT            NOT NULL,
    quantidade       INT            NOT NULL DEFAULT 1,
    preco_unitario   DECIMAL(10,2)  NOT NULL,
    subtotal         DECIMAL(10,2)  GENERATED ALWAYS AS
                         (quantidade * preco_unitario) STORED,
    PRIMARY KEY (id_item),
    CONSTRAINT fk_item_venda
        FOREIGN KEY (id_venda)
        REFERENCES venda(id_venda)
        ON UPDATE CASCADE ON DELETE CASCADE,
    CONSTRAINT fk_item_produto
        FOREIGN KEY (id_produto)
        REFERENCES produto(id_produto)
        ON UPDATE CASCADE ON DELETE RESTRICT
) ENGINE=InnoDB;

-- ============================================================
-- TABELA: garantia  (Composição de ItemVenda)
-- Enumeração EstadoGarantia implementada com ENUM do MySQL
-- ============================================================
CREATE TABLE garantia (
    id_garantia    INT     NOT NULL AUTO_INCREMENT,
    id_item        INT     NOT NULL UNIQUE,   -- 1 garantia por item
    data_inicio    DATE    NOT NULL,
    data_fim       DATE    NOT NULL,
    estado         ENUM(
                       'ACTIVA',
                       'EXPIRADA',
                       'CANCELADA'
                   )       NOT NULL DEFAULT 'ACTIVA',
    PRIMARY KEY (id_garantia),
    CONSTRAINT fk_garantia_item
        FOREIGN KEY (id_item)
        REFERENCES item_venda(id_item)
        ON UPDATE CASCADE ON DELETE CASCADE
) ENGINE=InnoDB;

-- ============================================================
-- TABELA: devolucao
-- ============================================================
CREATE TABLE devolucao (
    id_devolucao     INT          NOT NULL AUTO_INCREMENT,
    id_venda         INT          NOT NULL,
    motivo           VARCHAR(500) NOT NULL,
    data_devolucao   DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    estado_produto   VARCHAR(100) NOT NULL DEFAULT 'BOM',
    dentro_prazo     TINYINT(1)   NOT NULL DEFAULT 1,  -- 1=Sim, 0=Não
    PRIMARY KEY (id_devolucao),
    CONSTRAINT fk_devolucao_venda
        FOREIGN KEY (id_venda)
        REFERENCES venda(id_venda)
        ON UPDATE CASCADE ON DELETE RESTRICT
) ENGINE=InnoDB;

-- ============================================================
-- TABELA: reparacao
-- ============================================================
CREATE TABLE reparacao (
    id_reparacao     INT            NOT NULL AUTO_INCREMENT,
    id_produto       INT            NOT NULL,
    id_cliente       INT            NOT NULL,
    diagnostico      VARCHAR(500),
    orcamento        DECIMAL(10,2)  DEFAULT 0.00,
    estado           ENUM(
                         'PENDENTE',
                         'EM_CURSO',
                         'CONCLUIDA',
                         'CANCELADA'
                     )              NOT NULL DEFAULT 'PENDENTE',
    data_entrada     DATETIME       NOT NULL DEFAULT CURRENT_TIMESTAMP,
    data_conclusao   DATETIME,
    PRIMARY KEY (id_reparacao),
    CONSTRAINT fk_reparacao_produto
        FOREIGN KEY (id_produto)
        REFERENCES produto(id_produto)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT fk_reparacao_cliente
        FOREIGN KEY (id_cliente)
        REFERENCES cliente(id_cliente)
        ON UPDATE CASCADE ON DELETE RESTRICT
) ENGINE=InnoDB;

-- ============================================================
-- VIEWS ÚTEIS
-- ============================================================

-- View: stock em alerta (abaixo do nível mínimo)
CREATE VIEW vw_alerta_stock AS
    SELECT
        p.id_produto,
        p.codigo,
        p.nome,
        p.quantidade_stock,
        p.nivel_minimo_stock,
        c.nome AS categoria
    FROM produto p
    JOIN categoria c ON p.id_categoria = c.id_categoria
    WHERE p.quantidade_stock <= p.nivel_minimo_stock;

-- View: garantias activas
CREATE VIEW vw_garantias_activas AS
    SELECT
        g.id_garantia,
        p.nome        AS produto,
        cl.nome       AS cliente,
        g.data_inicio,
        g.data_fim,
        g.estado,
        DATEDIFF(g.data_fim, CURDATE()) AS dias_restantes
    FROM garantia g
    JOIN item_venda iv ON g.id_item     = iv.id_item
    JOIN venda      v  ON iv.id_venda   = v.id_venda
    JOIN produto    p  ON iv.id_produto = p.id_produto
    JOIN cliente    cl ON v.id_cliente  = cl.id_cliente
    WHERE g.estado = 'ACTIVA';

-- View: relatório de vendas
CREATE VIEW vw_relatorio_vendas AS
    SELECT
        v.id_venda,
        v.data_venda,
        cl.nome       AS cliente,
        g.nome        AS gestor,
        v.total_venda,
        COUNT(iv.id_item) AS total_itens
    FROM venda v
    JOIN cliente     cl ON v.id_cliente = cl.id_cliente
    JOIN gestor_loja g  ON v.id_gestor  = g.id_gestor
    JOIN item_venda  iv ON v.id_venda   = iv.id_venda
    GROUP BY v.id_venda, v.data_venda, cl.nome, g.nome, v.total_venda;

-- View: reparações em curso
CREATE VIEW vw_reparacoes_em_curso AS
    SELECT
        r.id_reparacao,
        p.nome   AS produto,
        cl.nome  AS cliente,
        r.diagnostico,
        r.orcamento,
        r.estado,
        r.data_entrada
    FROM reparacao r
    JOIN produto p  ON r.id_produto = p.id_produto
    JOIN cliente cl ON r.id_cliente = cl.id_cliente
    WHERE r.estado IN ('PENDENTE', 'EM_CURSO');

-- ============================================================
-- TRIGGER: actualizar total da venda após inserir item
-- ============================================================
DELIMITER $$
CREATE TRIGGER trg_actualizar_total_venda
AFTER INSERT ON item_venda
FOR EACH ROW
BEGIN
    UPDATE venda
    SET total_venda = (
        SELECT SUM(subtotal)
        FROM item_venda
        WHERE id_venda = NEW.id_venda
    )
    WHERE id_venda = NEW.id_venda;
END$$
DELIMITER ;

-- ============================================================
-- TRIGGER: gerar garantia automática após inserir item_venda
-- ============================================================
DELIMITER $$
CREATE TRIGGER trg_gerar_garantia
AFTER INSERT ON item_venda
FOR EACH ROW
BEGIN
    INSERT INTO garantia (id_item, data_inicio, data_fim, estado)
    VALUES (
        NEW.id_item,
        CURDATE(),
        DATE_ADD(CURDATE(), INTERVAL 1 YEAR),
        'ACTIVA'
    );
END$$
DELIMITER ;

-- ============================================================
-- TRIGGER: actualizar estado garantia quando expirada
-- ============================================================
DELIMITER $$
CREATE TRIGGER trg_verificar_estado_garantia
BEFORE UPDATE ON garantia
FOR EACH ROW
BEGIN
    IF CURDATE() > NEW.data_fim AND NEW.estado = 'ACTIVA' THEN
        SET NEW.estado = 'EXPIRADA';
    END IF;
END$$
DELIMITER ;

-- ============================================================
-- TRIGGER: reduzir stock após venda
-- ============================================================
DELIMITER $$
CREATE TRIGGER trg_reduzir_stock
AFTER INSERT ON item_venda
FOR EACH ROW
BEGIN
    UPDATE produto
    SET quantidade_stock = quantidade_stock - NEW.quantidade
    WHERE id_produto = NEW.id_produto;
END$$
DELIMITER ;

-- ============================================================
-- DADOS DE TESTE (dados iniciais)
-- ============================================================

INSERT INTO categoria (nome, descricao) VALUES
('Computadores',  'Desktops, laptops e workstations'),
('Periféricos',   'Teclados, ratos, monitores e outros'),
('Componentes',   'RAM, processadores, discos e placas'),
('Software',      'Sistemas operativos e aplicações');

INSERT INTO fornecedor (nome, contacto, email, endereco) VALUES
('TechAngola Lda',    '+244 923 000 001', 'contacto@techangola.ao', 'Luanda, Angola'),
('InfoStore SARL',    '+244 923 000 002', 'info@infostore.ao',      'Uíge, Angola'),
('Distribuidora Sol', '+244 923 000 003', 'sol@distribsol.ao',      'Benguela, Angola');

INSERT INTO cliente (nome, contacto, email, nif) VALUES
('João Manuel',     '+244 911 100 001', 'joao@email.com',   '001234567LA001'),
('Maria Fernandes', '+244 911 100 002', 'maria@email.com',  '001234568LA001'),
('Pedro Neto',      '+244 911 100 003', 'pedro@email.com',  '001234569LA001');

INSERT INTO gestor_loja (nome, utilizador, senha) VALUES
('Admin Sistema', 'admin', SHA2('admin123', 256));

INSERT INTO produto (codigo, nome, descricao, preco, quantidade_stock, nivel_minimo_stock, tipo, id_categoria, id_fornecedor) VALUES
('PC-001', 'Computador HP ProDesk 400',   'Desktop Intel Core i5, 8GB RAM, 512GB SSD', 150000.00, 10, 3, 'COMPUTADOR', 1, 1),
('LT-001', 'Laptop Dell Inspiron 15',     'Intel Core i7, 16GB RAM, 1TB HDD',          220000.00,  5, 2, 'COMPUTADOR', 1, 1),
('MN-001', 'Monitor LG 24" Full HD',      'Resolução 1920x1080, HDMI, VGA',             65000.00,  8, 2, 'PERIFERICO', 2, 2),
('TC-001', 'Teclado Mecânico Redragon',   'Switch Blue, RGB, ABNT2',                     18000.00, 15, 5, 'PERIFERICO', 2, 2),
('RM-001', 'Memória RAM Kingston 8GB',    'DDR4 2666MHz',                                12000.00, 20, 5, 'COMPONENTE', 3, 3),
('SW-001', 'Windows 11 Pro OEM',          'Licença original, 64-bit',                    35000.00, 12, 3, 'SOFTWARE',   4, 1);

-- ============================================================
-- FIM DO SCRIPT
-- ============================================================
