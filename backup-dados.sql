-- MySQL dump 10.13  Distrib 8.4.9, for Win64 (x86_64)
--
-- Host: localhost    Database: portariafacil
-- ------------------------------------------------------
-- Server version	8.4.9

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Dumping data for table `auditoria`
--

LOCK TABLES `auditoria` WRITE;
/*!40000 ALTER TABLE `auditoria` DISABLE KEYS */;
INSERT INTO `auditoria` (`id`, `usuario_id`, `acao`, `modulo`, `registro_id`, `descricao`, `criado_em`) VALUES (1,5,'CADASTRO','ENCOMENDAS',1,'Encomenda cadastrada. Transportadora: correios. Destinatário: 2. Unidade: 1.','2026-12-18 02:17:16'),(2,5,'CADASTRO','VISITANTES',1,'Visitante: Yago Santos | Unidade: 1 | Tipo: Visitante','2026-12-18 02:18:08'),(3,5,'ENTRADA','VISITANTES',1,'Entrada de visitante registrada pela portaria.','2026-12-18 02:18:41'),(4,5,'SAIDA','VISITANTES',1,'Saída de visitante registrada pela portaria.','2026-12-18 02:18:50'),(5,1,'CADASTRO','VISITANTES',2,'Visitante: Juan jesus | Unidade: 3 | Tipo: Visitante','2026-12-18 19:30:16'),(6,1,'ENTRADA','VISITANTES',2,'Entrada de visitante registrada pela portaria.','2026-12-18 19:30:23'),(7,1,'CADASTRO','VISITANTES',3,'Visitante: Livia Dultra | Unidade: 2 | Tipo: Visitante','2026-12-18 19:30:51'),(8,6,'CRIACAO','RESERVAS',1,'Reserva do espaço Churrasqueira, data 30/12/2026, turno Tarde. Status: Confirmada.','2026-12-18 19:32:30'),(9,7,'CADASTRO','ENCOMENDAS',2,'Encomenda cadastrada. Transportadora: Amazon. Destinatário: 6. Unidade: 3.','2026-12-18 19:41:46');
/*!40000 ALTER TABLE `auditoria` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping data for table `avisos`
--

LOCK TABLES `avisos` WRITE;
/*!40000 ALTER TABLE `avisos` DISABLE KEYS */;
INSERT INTO `avisos` (`id`, `titulo`, `mensagem`, `usuario_id`, `ativo`, `publicado_em`, `atualizado_em`) VALUES (1,'Manutencao programada','Informamos que havera manutencao nas areas comuns do condominio.',1,1,'2026-12-16 21:27:14','2026-12-18 19:23:08'),(2,'elevador quebrado','elvador n esta funcionando pela manha',5,1,'2026-12-18 02:08:37',NULL),(3,'Janela quebrada','Janela rachou hoje',7,1,'2026-12-18 19:43:06',NULL);
/*!40000 ALTER TABLE `avisos` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping data for table `encomendas`
--

LOCK TABLES `encomendas` WRITE;
/*!40000 ALTER TABLE `encomendas` DISABLE KEYS */;
INSERT INTO `encomendas` (`id`, `unidade_id`, `destinatario_id`, `cadastrado_por`, `transportadora`, `tipo`, `codigo_rastreio`, `observacao`, `pin_hash`, `pin_encriptado`, `status`, `recebida_em`, `retirada_em`, `retirado_por_nome`, `retirado_por_vinculo`, `retirada_sem_pin`, `tentativas_pin`, `bloqueado_ate`) VALUES (1,1,2,5,'correios','Pacote',NULL,'objeto frágil','$2a$11$g1R7R78j5yM5CCJfz.L/vOOm2ISzCh9OhCupFnJbp9EQy/jaKn.s.','CfDJ8KDABmkGHdVBnicStoX0bvF2iIOC7kRpWXY1vt7VTZfynCgR0hn0RZAkBvTk1p-BJ4dphjxW4B6jUBcV67C7619_eD48Mm8eri9YeFAgrPhCfrXLduNfqJHPwNsnyebjRw','Aguardando','2026-12-18 02:17:16',NULL,NULL,NULL,0,0,NULL),(2,3,6,7,'Amazon','Sacola','645485468','grande volume','$2a$11$N163VLQpMEkETkI1bE8WhucESclGXbECHEthysr9MicjOqEzcXzqi','CfDJ8MwuQ8tu6W5JtEvUmrK7PNj7j23CbTApYGSN6_uKnGWmkWjl2_s7NEvTxCqKpPylIRmHMcZ-Rvf9Np0ASzfngAwRHR8zvhNt_8PDU6BEWSwKRTrzceHpC9sU9lKIJcFUfw','Aguardando','2026-12-18 19:41:46',NULL,NULL,NULL,0,0,NULL);
/*!40000 ALTER TABLE `encomendas` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping data for table `espacos`
--

LOCK TABLES `espacos` WRITE;
/*!40000 ALTER TABLE `espacos` DISABLE KEYS */;
INSERT INTO `espacos` (`id`, `nome`, `descricao`, `capacidade`, `requer_aprovacao`, `limite_reservas_mes`, `ativo`, `criado_em`) VALUES (1,'Piscina','Espaço de lazer da pscina do condominio',15,1,10,1,'2026-12-18 19:27:58'),(2,'Churrasqueira','Area para a realização de churrascos',30,0,30,1,'2026-12-18 19:29:38');
/*!40000 ALTER TABLE `espacos` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping data for table `recuperacao_senha`
--

LOCK TABLES `recuperacao_senha` WRITE;
/*!40000 ALTER TABLE `recuperacao_senha` DISABLE KEYS */;
INSERT INTO `recuperacao_senha` (`id`, `usuario_id`, `token_hash`, `expira_em`, `utilizado`, `criado_em`) VALUES (1,1,'4E9FF5DA5A2635FCC63E8475A882149311D55803FC98CFC8F1395668EBFFE983','2026-12-18 02:53:36',1,'2026-12-17 23:23:36'),(2,3,'27E6528B8D78CB1D557BA10359D5B2FB09C1BD3C47E55AC259EBA61CD447720E','2026-12-18 03:10:17',1,'2026-12-17 23:40:16'),(3,3,'2D154EF03D74F03C5099C5BFBCF49B207C1D52BB8AF56A5078E8A846A3BBF047','2026-12-18 03:26:56',1,'2026-12-17 23:56:56'),(4,1,'19696E926DB2CC7187B0B810F116F2C7D741DE763504CCA5422D682FD42F5D03','2026-12-18 05:58:11',1,'2026-12-18 02:28:11');
/*!40000 ALTER TABLE `recuperacao_senha` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping data for table `reserva_convidados`
--

LOCK TABLES `reserva_convidados` WRITE;
/*!40000 ALTER TABLE `reserva_convidados` DISABLE KEYS */;
INSERT INTO `reserva_convidados` (`id`, `reserva_id`, `nome`) VALUES (1,1,'Jorge'),(2,1,'Claudio'),(3,1,'Jose');
/*!40000 ALTER TABLE `reserva_convidados` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping data for table `reservas`
--

LOCK TABLES `reservas` WRITE;
/*!40000 ALTER TABLE `reservas` DISABLE KEYS */;
INSERT INTO `reservas` (`id`, `espaco_id`, `unidade_id`, `usuario_id`, `data_reserva`, `turno`, `quantidade_convidados`, `status`, `regras_aceitas`, `regras_aceitas_em`, `aprovado_por`, `aprovado_em`, `observacao`, `criada_em`, `slot_ativo`) VALUES (1,2,3,6,'2026-12-30','Tarde',3,'Confirmada',1,'2026-12-18 19:32:30',NULL,NULL,'rggegsregge','2026-12-18 19:32:30',1);
/*!40000 ALTER TABLE `reservas` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping data for table `unidades`
--

LOCK TABLES `unidades` WRITE;
/*!40000 ALTER TABLE `unidades` DISABLE KEYS */;
INSERT INTO `unidades` (`id`, `identificacao`, `bloco`, `ativa`, `criado_em`) VALUES (1,'101','Bloco A',1,'2026-12-16 20:51:22'),(2,'102','Bloco A',1,'2026-12-16 21:01:58'),(3,'apartamento 78','Bloco C',1,'2026-12-18 19:24:08');
/*!40000 ALTER TABLE `unidades` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping data for table `usuarios`
--

LOCK TABLES `usuarios` WRITE;
/*!40000 ALTER TABLE `usuarios` DISABLE KEYS */;
INSERT INTO `usuarios` (`id`, `unidade_id`, `nome`, `email`, `telefone`, `senha_hash`, `perfil`, `ativo`, `criado_em`, `politica_privacidade_versao`, `politica_privacidade_aceita_em`) VALUES (1,NULL,'Administrador','admin@portariafacil.com',NULL,'$2a$11$.VycQEQVYgKbo08xt2tGlOgCib5H/ZAQwEyXiY365P7eq2.eXw3qu','PortariaSindico',1,'2026-12-16 20:28:06',NULL,NULL),(2,1,'Carlos Silva','carlos@portariafacil.com','71999999999','$2a$11$SoXJbqkb.ed9VMVyLaPiKuD.jXyuJZ9i96JQFcb9oA3SPWh3vAaXK','Morador',1,'2026-12-16 21:02:56',NULL,NULL),(3,NULL,'Alex Teixeira','teixeiraalex874@gmail.com','71988327557','$2a$11$lmgul6DIF3/PE08OT2LtR.PNK33nMuW1ujG8wcR6ZfoqtMAVjXjb6','Morador',1,'2026-12-17 23:36:16',NULL,NULL),(5,NULL,'Alex Funcionario','funcionario@gmail.com','71988327557','$2a$11$wgoiATiXnS/rEVDdyl0dDuc3qNiOYIlPnf5elBACRdzl9BXP3HPle','Funcionario',1,'2026-12-18 01:46:55','1.0','2026-12-18 04:46:55'),(6,3,'Yan Macedo Lima','morador2@portariafacil.com','98756611515','$2a$11$LgJYoCxqhbnZ9DjYMcw2KOdqfgzl.nGPNLVPYcIekr8wGdzu1iwsG','Morador',1,'2026-12-18 19:25:49','1.0','2026-12-18 22:25:49'),(7,NULL,'Vorcaro Junior Lima','funcionario2@portariafacil.com','8486484868','$2a$11$RMEAXW9NzsU9ZVhySVolMei4/pf67A8JCnbdVljpG18deyVY7w6Ya','Portaria',1,'2026-12-18 19:40:23','1.0','2026-12-18 22:40:23');
/*!40000 ALTER TABLE `usuarios` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping data for table `visitantes`
--

LOCK TABLES `visitantes` WRITE;
/*!40000 ALTER TABLE `visitantes` DISABLE KEYS */;
INSERT INTO `visitantes` (`id`, `unidade_id`, `cadastrado_por`, `nome`, `documento`, `tipo`, `observacao`, `status`, `entrada_em`, `saida_em`, `criado_em`) VALUES (1,1,5,'Yago Santos','10352958570','Visitante','sdafassaffadffda','Finalizado','2026-12-18 02:18:41','2026-12-18 02:18:50','2026-12-18 02:18:08'),(2,3,1,'Juan jesus','51651561414','Visitante','afdafafFDAFDFA','Dentro','2026-12-18 19:30:23',NULL,'2026-12-18 19:30:16'),(3,2,1,'Livia Dultra','65165112165516','Visitante','dssvfsgafafagaf','Aguardando',NULL,NULL,'2026-12-18 19:30:51');
/*!40000 ALTER TABLE `visitantes` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-12-19  0:03:53
