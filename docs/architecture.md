# Архитектура DocANAI

## Схема развёртывания

![Схема развёртывания](deployment.png)

Система разворачивается файлом `compose.yaml` из девяти сервисов.

| Сервис | Образ | Порты | Назначение |
|---|---|---|---|
| client | сборка `client/` | 3000:80 | nginx отдаёт приложение Vue и проксирует `/api/` в `docanai.api` |
| docanai.api | сборка `src/DocANAI.Api` | 8080:8080 | REST API, публикация задач в RabbitMQ |
| docanai.worker | сборка `src/DocANAI.Worker` | – | обработка задач: извлечение текста, эмбеддинги, поиск, генерация, отчёт |
| migrator | сборка `src/DocANAI.Migrator` | – | применяет миграции и завершается, после него стартуют API и воркер |
| db | `pgvector/pgvector:pg17` | 5444:5432 | PostgreSQL с расширением pgvector, том `pg_data` |
| rabbitmq | `rabbitmq:3-management` | 5672, 15672 | очередь задач |
| redis | `redis:alpine` | 6379 | кэш справочников API |
| minio | `pgsty/silo` | 9000, 9001 | исходные документы и отчёты, том `minio_data` |
| ollama | `ollama/ollama` | 11434 | модели gemma3:4b и multilingual-e5-base, том `ollama_data` |

## Структура данных RAG-конвейера

![Структура данных RAG-конвейера](rag-data.png)

| Данные | Где хранятся | Параметры |
|---|---|---|
| Исходный документ | MinIO, путь в `source_document` | PDF, DOCX, TXT, MD |
| Текст документа | память воркера | – |
| Фрагменты | `document_chunk`: `chunk_index`, `content`, `page_number` | `Chunking:ChunkSizeTokens` = 400, `Chunking:OverlapTokens` = 40 |
| Векторы фрагментов | `document_chunk.embedding`, `vector(768)` | `Ollama:EmbeddingBatchSize` = 32 |
| Вопросы | `question` | – |
| Вектор вопроса | память воркера | – |
| Найденные фрагменты | – | `Search:TopK` = 5, косинусное расстояние, в пределах задачи |
| Ответ | `answer` | шаблон промпта из файла |
| Отчёт | MinIO, путь в `report` | XLSX или DOCX |

Исходники схем лежат в `docs/diagrams` в формате Graphviz, PNG собирается командой `dot -Tpng <файл>.dot -o <файл>.png`.
