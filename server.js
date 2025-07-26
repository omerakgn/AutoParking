const express = require('express');
const jwt = require('jsonwebtoken');
const { db } = require('./firebase');

const app = express();
app.use(express.json());

const JWT_SECRET = 'your_jwt_secret'; // Use a strong secret in production

// User Registration
app.post('/register', async (req, res) => {
    const { email, password } = req.body;
    // Save user to Firestore
    await db.collection('users').doc(email).set({ password });
    res.status(201).send('User registered');
});

// User Login
app.post('/login', async (req, res) => {
    const { email, password } = req.body;
    const userDoc = await db.collection('users').doc(email).get();

    if (!userDoc.exists || userDoc.data().password !== password) {
        return res.status(401).send('Invalid credentials');
    }

    const token = jwt.sign({ email }, JWT_SECRET, { expiresIn: '1h' });
    res.json({ token });
});

// Middleware to verify JWT
const authenticateJWT = (req, res, next) => {
    const token = req.headers['authorization'];

    if (token) {
        jwt.verify(token, JWT_SECRET, (err, user) => {
            if (err) {
                return res.sendStatus(403);
            }
            req.user = user;
            next();
        });
    } else {
        res.sendStatus(401);
    }
};

// Protected Route Example
app.get('/protected', authenticateJWT, (req, res) => {
    res.send('This is a protected route');
});

app.listen(3000, () => {
    console.log('Server is running on port 3000');
}); 