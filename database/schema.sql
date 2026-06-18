-- TABLES

CREATE TABLE users (
    id          SERIAL PRIMARY KEY,
    email       VARCHAR(200) UNIQUE NOT NULL,
    name        VARCHAR(100) NOT NULL,
    password    VARCHAR(300) NOT NULL,
    created_at  TIMESTAMP DEFAULT NOW()
);

CREATE TABLE categories (
    id      SERIAL PRIMARY KEY,
    name    VARCHAR(100) NOT NULL,
    icon    VARCHAR(50),
    color   VARCHAR(10)
);

INSERT INTO categories (name, icon, color) VALUES
('Food & Dining',    'pi-shopping-cart', '#FF6384'),
('Transport',        'pi-car',           '#36A2EB'),
('Utilities',        'pi-bolt',          '#FFCE56'),
('Entertainment',    'pi-video',         '#4BC0C0'),
('Health',           'pi-heart',         '#9966FF'),
('Shopping',         'pi-tag',           '#FF9F40'),
('Education',        'pi-book',          '#C9CBCF'),
('Income',           'pi-wallet',        '#4CAF50'),
('Miscellaneous',    'pi-ellipsis-h',    '#9E9E9E');

CREATE TABLE transactions (
    id                  SERIAL PRIMARY KEY,
    user_id             INT NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    category_id         INT NOT NULL REFERENCES categories(id),
    amount              DECIMAL(12,2) NOT NULL,
    type                VARCHAR(10) NOT NULL CHECK (type IN ('income','expense')),
    description         VARCHAR(300),
    transaction_date    DATE NOT NULL,
    is_recurring        BOOLEAN DEFAULT FALSE,
    created_at          TIMESTAMP DEFAULT NOW()
);

CREATE TABLE budgets (
    id          SERIAL PRIMARY KEY,
    user_id     INT NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    category_id INT NOT NULL REFERENCES categories(id),
    amount      DECIMAL(12,2) NOT NULL,
    month       INT NOT NULL CHECK (month BETWEEN 1 AND 12),
    year        INT NOT NULL,
    UNIQUE (user_id, category_id, month, year)
);

CREATE TABLE savings_goals (
    id              SERIAL PRIMARY KEY,
    user_id         INT NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    name            VARCHAR(200) NOT NULL,
    target_amount   DECIMAL(12,2) NOT NULL,
    saved_amount    DECIMAL(12,2) NOT NULL DEFAULT 0,
    deadline        DATE,
    is_completed    BOOLEAN DEFAULT FALSE,
    created_at      TIMESTAMP DEFAULT NOW()
);

-- STORED PROCEDURES

CREATE OR REPLACE FUNCTION sp_get_categories()
RETURNS TABLE (id INT, name VARCHAR, icon VARCHAR, color VARCHAR)
LANGUAGE plpgsql AS $$
BEGIN
    RETURN QUERY SELECT c.id, c.name, c.icon, c.color FROM categories c ORDER BY c.id;
END;
$$;

CREATE OR REPLACE FUNCTION sp_create_user(p_email VARCHAR, p_name VARCHAR, p_password VARCHAR)
RETURNS INT LANGUAGE plpgsql AS $$
DECLARE v_id INT;
BEGIN
    INSERT INTO users (email, name, password) VALUES (p_email, p_name, p_password) RETURNING id INTO v_id;
    RETURN v_id;
END;
$$;

CREATE OR REPLACE FUNCTION sp_get_user_by_email(p_email VARCHAR)
RETURNS TABLE (id INT, email VARCHAR, name VARCHAR, password VARCHAR)
LANGUAGE plpgsql AS $$
BEGIN
    RETURN QUERY SELECT u.id, u.email, u.name, u.password FROM users u WHERE u.email = p_email;
END;
$$;

CREATE OR REPLACE FUNCTION sp_get_transactions(p_user_id INT, p_month INT, p_year INT)
RETURNS TABLE (
    id INT, category_id INT, category_name VARCHAR, category_icon VARCHAR, category_color VARCHAR,
    amount DECIMAL, type VARCHAR, description VARCHAR, transaction_date DATE, is_recurring BOOLEAN
) LANGUAGE plpgsql AS $$
BEGIN
    RETURN QUERY
    SELECT t.id, t.category_id, c.name, c.icon, c.color, t.amount, t.type,
           t.description, t.transaction_date, t.is_recurring
    FROM transactions t
    JOIN categories c ON c.id = t.category_id
    WHERE t.user_id = p_user_id
      AND EXTRACT(MONTH FROM t.transaction_date) = p_month
      AND EXTRACT(YEAR FROM t.transaction_date) = p_year
    ORDER BY t.transaction_date DESC;
END;
$$;

CREATE OR REPLACE FUNCTION sp_get_all_transactions(p_user_id INT)
RETURNS TABLE (
    id INT, category_id INT, category_name VARCHAR, category_icon VARCHAR, category_color VARCHAR,
    amount DECIMAL, type VARCHAR, description VARCHAR, transaction_date DATE, is_recurring BOOLEAN
) LANGUAGE plpgsql AS $$
BEGIN
    RETURN QUERY
    SELECT t.id, t.category_id, c.name, c.icon, c.color, t.amount, t.type,
           t.description, t.transaction_date, t.is_recurring
    FROM transactions t
    JOIN categories c ON c.id = t.category_id
    WHERE t.user_id = p_user_id
    ORDER BY t.transaction_date DESC;
END;
$$;

CREATE OR REPLACE FUNCTION sp_insert_transaction(
    p_user_id INT, p_category_id INT, p_amount DECIMAL,
    p_type VARCHAR, p_description VARCHAR, p_date DATE, p_is_recurring BOOLEAN
) RETURNS INT LANGUAGE plpgsql AS $$
DECLARE v_id INT;
BEGIN
    INSERT INTO transactions (user_id, category_id, amount, type, description, transaction_date, is_recurring)
    VALUES (p_user_id, p_category_id, p_amount, p_type, p_description, p_date, p_is_recurring)
    RETURNING id INTO v_id;
    RETURN v_id;
END;
$$;

CREATE OR REPLACE FUNCTION sp_delete_transaction(p_id INT, p_user_id INT)
RETURNS VOID LANGUAGE plpgsql AS $$
BEGIN
    DELETE FROM transactions WHERE id = p_id AND user_id = p_user_id;
END;
$$;

CREATE OR REPLACE FUNCTION sp_get_monthly_summary(p_user_id INT, p_month INT, p_year INT)
RETURNS TABLE (category_name VARCHAR, total DECIMAL, type VARCHAR)
LANGUAGE plpgsql AS $$
BEGIN
    RETURN QUERY
    SELECT c.name, SUM(t.amount)::DECIMAL, t.type
    FROM transactions t
    JOIN categories c ON c.id = t.category_id
    WHERE t.user_id = p_user_id
      AND EXTRACT(MONTH FROM t.transaction_date) = p_month
      AND EXTRACT(YEAR FROM t.transaction_date) = p_year
    GROUP BY c.name, t.type;
END;
$$;

CREATE OR REPLACE FUNCTION sp_get_trend(p_user_id INT, p_months INT)
RETURNS TABLE (month_label VARCHAR, total_income DECIMAL, total_expense DECIMAL)
LANGUAGE plpgsql AS $$
BEGIN
    RETURN QUERY
    SELECT TO_CHAR(DATE_TRUNC('month', t.transaction_date), 'Mon YYYY'),
           SUM(CASE WHEN t.type = 'income' THEN t.amount ELSE 0 END)::DECIMAL,
           SUM(CASE WHEN t.type = 'expense' THEN t.amount ELSE 0 END)::DECIMAL
    FROM transactions t
    WHERE t.user_id = p_user_id
      AND t.transaction_date >= DATE_TRUNC('month', NOW()) - ((p_months - 1) * INTERVAL '1 month')
    GROUP BY DATE_TRUNC('month', t.transaction_date)
    ORDER BY DATE_TRUNC('month', t.transaction_date);
END;
$$;

CREATE OR REPLACE FUNCTION sp_upsert_budget(
    p_user_id INT, p_category_id INT, p_amount DECIMAL, p_month INT, p_year INT
) RETURNS VOID LANGUAGE plpgsql AS $$
BEGIN
    INSERT INTO budgets (user_id, category_id, amount, month, year)
    VALUES (p_user_id, p_category_id, p_amount, p_month, p_year)
    ON CONFLICT (user_id, category_id, month, year)
    DO UPDATE SET amount = EXCLUDED.amount;
END;
$$;

CREATE OR REPLACE FUNCTION sp_delete_budget(p_id INT, p_user_id INT)
RETURNS VOID LANGUAGE plpgsql AS $$
BEGIN
    DELETE FROM budgets WHERE id = p_id AND user_id = p_user_id;
END;
$$;

CREATE OR REPLACE FUNCTION sp_get_budgets_with_spending(p_user_id INT, p_month INT, p_year INT)
RETURNS TABLE (
    budget_id INT, category_id INT, category_name VARCHAR,
    budget_amount DECIMAL, spent DECIMAL
) LANGUAGE plpgsql AS $$
BEGIN
    RETURN QUERY
    SELECT b.id, b.category_id, c.name, b.amount,
           COALESCE(SUM(t.amount), 0)::DECIMAL
    FROM budgets b
    JOIN categories c ON c.id = b.category_id
    LEFT JOIN transactions t ON t.category_id = b.category_id
        AND t.user_id = b.user_id
        AND t.type = 'expense'
        AND EXTRACT(MONTH FROM t.transaction_date) = p_month
        AND EXTRACT(YEAR FROM t.transaction_date) = p_year
    WHERE b.user_id = p_user_id AND b.month = p_month AND b.year = p_year
    GROUP BY b.id, b.category_id, c.name, b.amount;
END;
$$;

CREATE OR REPLACE FUNCTION sp_get_savings_goals(p_user_id INT)
RETURNS TABLE (
    id INT, name VARCHAR, target_amount DECIMAL,
    saved_amount DECIMAL, deadline DATE, is_completed BOOLEAN
) LANGUAGE plpgsql AS $$
BEGIN
    RETURN QUERY
    SELECT g.id, g.name, g.target_amount, g.saved_amount, g.deadline, g.is_completed
    FROM savings_goals g
    WHERE g.user_id = p_user_id
    ORDER BY g.is_completed, g.deadline NULLS LAST;
END;
$$;

CREATE OR REPLACE FUNCTION sp_insert_savings_goal(
    p_user_id INT, p_name VARCHAR, p_target DECIMAL, p_deadline DATE
) RETURNS INT LANGUAGE plpgsql AS $$
DECLARE v_id INT;
BEGIN
    INSERT INTO savings_goals (user_id, name, target_amount, deadline)
    VALUES (p_user_id, p_name, p_target, p_deadline)
    RETURNING id INTO v_id;
    RETURN v_id;
END;
$$;

CREATE OR REPLACE FUNCTION sp_add_to_savings(p_id INT, p_user_id INT, p_amount DECIMAL)
RETURNS VOID LANGUAGE plpgsql AS $$
BEGIN
    UPDATE savings_goals
    SET saved_amount = saved_amount + p_amount,
        is_completed = (saved_amount + p_amount >= target_amount)
    WHERE id = p_id AND user_id = p_user_id;
END;
$$;

CREATE OR REPLACE FUNCTION sp_delete_savings_goal(p_id INT, p_user_id INT)
RETURNS VOID LANGUAGE plpgsql AS $$
BEGIN
    DELETE FROM savings_goals WHERE id = p_id AND user_id = p_user_id;
END;
$$;
