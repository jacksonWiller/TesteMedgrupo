-- ========================================
-- INSERTS PARA TABELA Contatos
-- ========================================

-- Inserir contatos de exemplo
INSERT INTO Contatos (Id, Nome, DataNascimento, Sexo, Ativo, Removido)
VALUES
  -- Masculino
  ('a1b2c3d4-e5f6-7890-a1b2-c3d4e5f67890', 'João Silva Santos', '1990-05-15', 0, 1, 0),
  ('b2c3d4e5-f6a7-8901-b2c3-d4e5f6a78901', 'Pedro Henrique Alves', '2000-03-30', 0, 1, 0),
  ('c3d4e5f6-a7b8-9012-c3d4-e5f6a7b89012', 'Carlos Eduardo Costa', '1985-11-22', 0, 1, 0),

  -- Feminino
  ('d4e5f6a7-b8c9-0123-d4e5-f6a7b8c90123', 'Maria Oliveira Costa', '1985-08-22', 1, 1, 0),
  ('e5f6a7b8-c9d0-1234-e5f6-a7b8c9d01234', 'Ana Paula Rodrigues', '1998-11-05', 1, 1, 0),
  ('f6a7b8c9-d0e1-2345-f6a7-b8c9d0e12345', 'Juliana Santos Pereira', '1992-07-18', 1, 1, 0),

  -- Outros
  ('a7b8c9d0-e1f2-3456-a7b8-c9d0e1f23456', 'Alex Santos Pereira', '1995-12-10', 2, 1, 0),

  -- Inativo
  ('b8c9d0e1-f2a3-4567-b8c9-d0e1f2a34567', 'Roberto Silva Inativo', '1980-01-25', 0, 0, 0),

  -- Removido
  ('c9d0e1f2-a3b4-5678-c9d0-e1f2a3b45678', 'Patricia Lima Removida', '1988-09-14', 1, 1, 1);

  