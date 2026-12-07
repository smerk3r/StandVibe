# Настройка сцен в Unity

Создай две сцены и добавь их в Build Settings в таком порядке:
1. `Login`
2. `Arena`

## Сцена Login
1. Создай пустой GameObject `AuthManager` и добавь компонент `AuthManager`.
2. Создай Canvas (Screen Space - Overlay).
3. Добавь два Input Field (логин и пароль), Text для статуса и кнопки `Register` и `Login`.
4. Создай объект `AuthPanel`, добавь компонент `AuthPanel`, назначь поля в Inspector.
5. Создай панель `MenuRoot` с Text приветствия и кнопками `Play`, `Logout`, `Quit`. Изначально отключи `MenuRoot`.
6. Добавь `MainMenuController` и назначь ссылки на `MenuRoot` и `AuthRoot`.
7. Подключи OnClick кнопок к методам компонентов.

## Сцена Arena
1. Создай Plane как пол и несколько Cube как укрытия.
2. Создай Capsule `Player`, добавь `CharacterController` и `PlayerController`.
3. Добавь Camera дочерним объектом Player в позиции (0, 1.6, 0), назначь её в `cameraPivot`.
4. Добавь на Player компонент `WeaponController`, назначь Camera в `playerCamera`.
5. Создай несколько Cube-мишеней и добавь на них `TargetDummy`.
6. Добавь Directional Light и сохрани сцену как `Arena`.

Управление: WASD — движение, мышь — обзор, левая кнопка мыши — отметить тренировочную мишень, Esc — освободить курсор.
