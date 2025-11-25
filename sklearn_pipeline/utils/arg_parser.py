import argparse
import configparser
import os
import pickle


def save_config(output_path, experiment_name, config_dict):
    '''
    This function was adapted from the STREAMLINE repository(https://github.com/UrbsLab/STREAMLINE/blob/main/streamline/utils/parser_helpers.py)
    '''
    if not os.path.exists(config_dict['output_path']):
        os.mkdir(str(config_dict['output_path']))
    with open(output_path + '/' + experiment_name + '_params.pickle', 'wb') as file:
        pickle.dump(config_dict, file, protocol=pickle.HIGHEST_PROTOCOL)


def parser_function(argv):
    parser = argparse.ArgumentParser(description="ArgumentParser for the run.py")
    parser.add_argument('--config', '-c',
                        dest='config', type=str, default="",
                        help='flag to load config file')
    args, unknown = parser.parse_known_args(argv[1:])
    mode_params = vars(args)

    config_dict = dict()
    if mode_params["config"] != "":
        config_file = mode_params['config']
        config = configparser.ConfigParser(
            comment_prefixes=('#', ';'),
            inline_comment_prefixes=('#', ';')
        )
        config.read(config_file)
        for s in config.sections():
            config_dict.update({k: eval(v) for k, v in config.items(s)})
        save_config(config_dict['output_path'],
                    config_dict['experiment_name'],
                    config_dict)

    return config_dict
