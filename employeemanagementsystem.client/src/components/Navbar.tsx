//interface NavbarProps {
//    onNavigate: (page: string) => void;
//}

//const Navbar = ({ onNavigate }: NavbarProps) => {
//    return (
//        <nav style={{ background: "#222", padding: "12px" }}>
//            <button
//                style={{
//                    color: "white",
//                    background: "transparent",
//                    border: "none",
//                    marginRight: "20px",
//                    cursor: "pointer",
//                }}
//                onClick={() => onNavigate("home")}
//            >
//                Home
//            </button>

//            <button
//                style={{
//                    color: "white",
//                    background: "transparent",
//                    border: "none",
//                    cursor: "pointer",
//                }}
//                onClick={() => onNavigate("create")}
//            >
//                Create Employee
//            </button>
//        </nav>
//    );
//};

//export default Navbar;
import React from 'react';
import { NavLink } from 'react-router-dom';

const Navbar: React.FC = () => {
    return (
        <nav className="navbar navbar-expand-lg navbar-dark bg-dark shadow">
            <div className="container">
                {/* Navbar Brand - 'to' use kora hoyeche */}
                <NavLink className="navbar-brand" to="/">
                    Employee Management
                </NavLink>

                <div className="collapse navbar-collapse">
                    <ul className="navbar-nav me-auto mb-2 mb-lg-0">
                        <li className="nav-item">
                            {/* 'to' use kora hoyeche href er bodole */}
                            <NavLink
                                className={({ isActive }) =>
                                    isActive ? "nav-link active fw-bold" : "nav-link"
                                }
                                to="/"
                            >
                                Employee List
                            </NavLink>
                        </li>
                        <li className="nav-item">
                            <NavLink
                                className={({ isActive }) =>
                                    isActive ? "nav-link active fw-bold" : "nav-link"
                                }
                                to="/create"
                            >
                                Add Employee
                            </NavLink>
                        </li>
                    </ul>
                </div>
            </div>
        </nav>
    );
};

export default Navbar;