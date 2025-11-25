from sklearn.linear_model import LogisticRegression
from sklearn.ensemble import RandomForestClassifier
from sklearn.svm import SVC
from skXCS import XCS
from skExSTraCS import ExSTraCS
from skheros.heros import HEROS
from sklearn.base import BaseEstimator, ClassifierMixin
from sklearn.tree import DecisionTreeClassifier
from sklearn.naive_bayes import GaussianNB
from sklearn.neural_network import MLPClassifier as MLP
from xgboost import XGBClassifier as XGB
from gplearn.genetic import SymbolicClassifier as GP
from sklearn.multiclass import OneVsRestClassifier
from utils.ek import knowlege_gen


# deprecated wrapper for HEROS to make it compatible with sklearn, kept for backward compatibility, replaced with heros_train.py
class HEROSWrapper(BaseEstimator, ClassifierMixin):
    def __init__(self, outcome_type, iterations, pop_size, cross_prob, mut_prob, nu, beta,
                 theta_sel, fitness_function, subsumption, rsl, feat_track, model_iterations, model_pop_size,
                 model_pop_init, new_gen, merge_prob, rule_pop_init, compaction, track_performance, model_tracking,
                 stored_rule_iterations, stored_model_iterations, random_state, verbose, row_id, cat_feat_indexes, ek):

        self.outcome_type = outcome_type
        self.iterations = iterations
        self.pop_size = pop_size
        self.cross_prob = cross_prob
        self.mut_prob = mut_prob
        self.nu = nu
        self.beta = beta
        self.theta_sel = theta_sel
        self.fitness_function = fitness_function
        self.subsumption = subsumption
        self.rsl = rsl
        self.feat_track = feat_track
        self.model_iterations = model_iterations
        self.model_pop_size = model_pop_size
        self.model_pop_init = model_pop_init
        self.new_gen = new_gen
        self.merge_prob = merge_prob
        self.rule_pop_init = rule_pop_init
        self.compaction = compaction
        self.track_performance = track_performance
        self.model_tracking = model_tracking
        self.stored_rule_iterations = stored_rule_iterations
        self.stored_model_iterations = stored_model_iterations
        self.random_state = random_state
        self.verbose = verbose

        self.model = self.model = HEROS(
            outcome_type=self.outcome_type,
            iterations=self.iterations,
            pop_size=self.pop_size,
            cross_prob=self.cross_prob,
            mut_prob=self.mut_prob,
            nu=self.nu,
            beta=self.beta,
            theta_sel=self.theta_sel,
            fitness_function=self.fitness_function,
            subsumption=self.subsumption,
            rsl=self.rsl,
            feat_track=self.feat_track,
            model_iterations=self.model_iterations,
            model_pop_size=self.model_pop_size,
            model_pop_init=self.model_pop_init,
            new_gen=self.new_gen,
            merge_prob=self.merge_prob,
            rule_pop_init=self.rule_pop_init,
            compaction=self.compaction,
            track_performance=self.track_performance,
            model_tracking=self.model_tracking,
            stored_rule_iterations=self.stored_rule_iterations,
            stored_model_iterations=self.stored_model_iterations,
            random_state=self.random_state,
            verbose=self.verbose
        )
        # fit-time extra args
        self.row_id = row_id
        self.cat_feat_indexes = cat_feat_indexes
        self.ek = ek

    def fit(self, X, y):
        self.model = self.model.fit(
            X, y,
            row_id=self.row_id,
            cat_feat_indexes=self.cat_feat_indexes,
            ek=self.ek
        )
        return self

    def predict(self, X):
        return self.model.predict(X)

    def predict_proba(self, X):
        return self.model.predict_proba(X)


def get_model_registry(X, ek):
    iterations = 200000
    pop_size = 5000
    nu = 1
    model_iterations = 150
    model_pop_size = 1500
    cat_feat_indexes = list(range(X.shape[1]))
    model_registry = {
        "LogisticRegression": LogisticRegression(
            penalty="l2",
            C=1.0,
            solver="lbfgs",
            multi_class="multinomial",
            max_iter=30000,
            n_jobs=-1,
            random_state=42
        ),
        "NB": GaussianNB(),
        "DT": DecisionTreeClassifier(
            criterion="gini",  # or "entropy" / "log_loss"
            max_depth=15,
            min_samples_split=5,
            min_samples_leaf=2,
            max_features=None,
            random_state=42
        ),
        "RandomForest": RandomForestClassifier(n_estimators=1500, random_state=42),
        "SVC": SVC(kernel="rbf", probability=True, random_state=42),
        "GP": OneVsRestClassifier(GP(
            generations=20,
            population_size=2000,
            function_set=('add', 'sub', 'mul', 'div', 'sqrt', 'log', 'abs', 'sin', 'cos', 'tan'),
            random_state=42,
            verbose=0
        )),
        "XGB": XGB(
            objective="multi:softmax",
            num_class=7,
            n_estimators=1000,
            max_depth=6,
            learning_rate=0.03,
            subsample=0.8,
            colsample_bytree=0.8,
            reg_alpha=0.1,
            reg_lambda=1.0,
            min_child_weight=3,
            gamma=0,
            n_jobs=-1,
            random_state=42,
            tree_method="hist"
        ),
        "ANN": MLP(
            hidden_layer_sizes=(512, 256, 128, 64),
            activation="relu",
            solver="adam",
            alpha=1e-5,
            learning_rate="adaptive",
            max_iter=6000,
            early_stopping=True,
            validation_fraction=0.1,
            random_state=42
        ),
        "XCS": XCS(learning_iterations=25000, N=12000, p_general=0.6, random_state=42),
        "ExSTraCS": ExSTraCS(learning_iterations=250000, N=12000),
        "HEROS": HEROSWrapper(outcome_type='class', iterations=iterations,
                              pop_size=pop_size, cross_prob=0.8,
                              mut_prob=0.04, nu=nu, beta=0.2,
                              theta_sel=0.5,
                              fitness_function='pareto', subsumption='both',
                              rsl=0, feat_track='end',
                              model_iterations=model_iterations,
                              model_pop_size=model_pop_size, model_pop_init='target_acc',
                              new_gen=1.0,
                              merge_prob=0.1,
                              rule_pop_init=None, compaction='sub',
                              track_performance=10000, model_tracking=True,
                              stored_rule_iterations='500,1000,5000,10000,50000',
                              stored_model_iterations='10,50,100',
                              random_state=42, verbose=True, row_id=None,
                              cat_feat_indexes=cat_feat_indexes, ek=ek)

    }
    return model_registry


def load_models_from_config(config, X, df):
    selected_models = config["models"]
    feature_names = X.columns
    ek = knowlege_gen(df, X, config["class_label"], config["max_instances"], None, None, False, config["output_path"], 0.2, feature_names)
    model_registry = get_model_registry(X, ek)
    models = {name: model_registry[name] for name in selected_models if name in model_registry}

    missing = set(selected_models) - set(model_registry)
    if missing:
        raise ValueError(f"Models not found in registry: {missing}")

    return models
