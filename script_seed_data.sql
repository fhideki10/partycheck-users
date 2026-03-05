-- ============================================================
-- SCRIPT DE DADOS INICIAIS
-- Sistema de Confirmação de Eventos - PartyCheck
-- ============================================================
-- Execute após o script_schema.sql
-- ============================================================

-- ============================================================
-- 1. PERFIS DE USUÁRIO
-- ============================================================

INSERT INTO TB_PERFIL_USUARIO (ID_PERFIL, NOME_PERFIL, DESCRICAO) VALUES
(1, 'ADMIN', 'Administrador do backoffice com acesso completo ao sistema'),
(2, 'COMPANY_ADMIN', 'Administrador da empresa (buffet) com acesso à gestão de eventos da sua empresa'),
(3, 'PARTY_OWNER', 'Dono da festa com acesso apenas ao seu evento');

-- ============================================================
-- 2. TIPOS DE TARIFA
-- ============================================================

INSERT INTO TB_TIPO_TARIFA (ID_TIPO_TARIFA, NOME_TIPO_TARIFA, DESC_TIPO_TARIFA) VALUES
(1, 'GRATUITO', 'Plano gratuito com recursos limitados'),
(2, 'BASICO', 'Plano básico com recursos essenciais'),
(3, 'PROFISSIONAL', 'Plano profissional com recursos avançados'),
(4, 'ENTERPRISE', 'Plano empresarial com recursos ilimitados');

-- ============================================================
-- 3. TIPOS DE EVENTO
-- ============================================================

INSERT INTO TB_TIPO_EVENTO (ID_TIPO_EVENTO, DESC_TIPO_EVENTO) VALUES
(1, 'Festa Infantil'),
(2, 'Casamento'),
(3, 'Aniversário'),
(4, 'Formatura'),
(5, 'Confraternização'),
(6, 'Chá de Bebê'),
(7, 'Batizado'),
(8, 'Outros');


