-- 用户表（sys_user）
DROP TABLE IF EXISTS sys_user;
CREATE TABLE sys_user (
    id           BIGSERIAL PRIMARY KEY,
    username     VARCHAR(50)  NOT NULL UNIQUE,
    password     VARCHAR(200) NOT NULL,
    nickname     VARCHAR(50),
    email        VARCHAR(100),
    phone        VARCHAR(20),
    status       SMALLINT DEFAULT 1, -- 1正常 0禁用
    created_at   TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at   TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- 角色表（sys_role）
DROP TABLE IF EXISTS sys_role;
CREATE TABLE sys_role (
    id         BIGSERIAL PRIMARY KEY,
    role_name  VARCHAR(50) NOT NULL,
    role_code  VARCHAR(50) NOT NULL UNIQUE,
    remark     VARCHAR(200),
    status     SMALLINT DEFAULT 1,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- 用户角色关系表（多对多）
DROP TABLE IF EXISTS sys_user_role;
CREATE TABLE sys_user_role (
    id      BIGSERIAL PRIMARY KEY,
    user_id BIGINT NOT NULL,
    role_id BIGINT NOT NULL
);

-- API 权限表（核心）
DROP TABLE IF EXISTS sys_api_permission;
CREATE TABLE sys_api_permission (
    id          BIGSERIAL PRIMARY KEY,
    api_name    VARCHAR(100),
    api_path    VARCHAR(200) NOT NULL,   -- /api/role/list
    http_method VARCHAR(10),             -- GET/POST/PUT/DELETE
    code        VARCHAR(100) UNIQUE,      -- 权限编码
    remark      VARCHAR(200)
);

-- 角色 API 权限关系表
DROP TABLE IF EXISTS sys_role_api;
CREATE TABLE sys_role_api (
    id          BIGSERIAL PRIMARY KEY,
    role_id     BIGINT NOT NULL,
    api_id      BIGINT NOT NULL
);

-- 菜单表（sys_menu）
DROP TABLE IF EXISTS sys_menu;
CREATE TABLE sys_menu (
    id          BIGSERIAL PRIMARY KEY,
    parent_id   BIGINT DEFAULT 0,
    name        VARCHAR(50),
    path        VARCHAR(200),
    component   VARCHAR(200),
    icon        VARCHAR(100),
    type        SMALLINT,  -- 0目录 1菜单
    sort        INT DEFAULT 0,
    status      SMALLINT DEFAULT 1
);

-- 菜单按钮表（sys_menu_button）
DROP TABLE IF EXISTS sys_menu_button;
CREATE TABLE sys_menu_button (
    id        BIGSERIAL PRIMARY KEY,
    menu_id   BIGINT NOT NULL,
    name      VARCHAR(50),
    code      VARCHAR(100),  -- add/delete/export
    api_path  VARCHAR(200),
    method    VARCHAR(10)
);

-- 角色菜单关系表
DROP TABLE IF EXISTS sys_role_menu;
CREATE TABLE sys_role_menu (
    id      BIGSERIAL PRIMARY KEY,
    role_id BIGINT NOT NULL,
    menu_id BIGINT NOT NULL
);

-- 角色按钮权限表
DROP TABLE IF EXISTS sys_role_button;
CREATE TABLE sys_role_button (
    id        BIGSERIAL PRIMARY KEY,
    role_id   BIGINT NOT NULL,
    button_id BIGINT NOT NULL
);